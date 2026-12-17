using System;
using System.Collections.Generic;
using DialogueSystem;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Room Overview Mode: on the ToggleRoomOverview action, holds the player and, after a short
/// preparation (PreparingOverview, for the drone to fly off-screen), blends to a static overview
/// camera framed by the <see cref="RoomOverviewConfig"/> of the room the player is in; the same
/// action blends back and gives control back once the blend ends.
///
/// The gameplay cameras are never touched: the overview camera only goes above the live camera's
/// priority and back to 0, so the Brain returns to whatever was live, with its state intact. The
/// blend (duration and curve per room) goes through CinemachineCore.GetBlendOverride, chained like
/// RoomCameraSwitcher does. The player is held with an InputHandler gameplay blocker, never with
/// SetCanMove or Time.timeScale, so the world keeps running and other systems' locks are respected.
/// </summary>
[DisallowMultipleComponent]
public class RoomOverviewController : MonoBehaviour
{
    private const int InactivePriority = 0;
    // Above gameplay (10) and below cinematics (20). Raised further if the live camera is higher.
    private const int DefaultMinimumPriority = 15;
    // The Brain starts a blend on its next update after a priority change; a pending override that
    // nothing consumed after this many frames is dropped so it can't hijack an unrelated blend.
    private const int PendingBlendFrameWindow = 2;
    private const float FallbackAspect = 16f / 9f;
    private const float DefaultPreEnterDelay = 1f;

    private enum PendingBlend
    {
        None,
        Enter,
        Exit,
    }

    [Tooltip("Brain on the main camera. Empty = the Brain that drives the overview camera.")]
    [SerializeField] private CinemachineBrain _brain;
    [Tooltip("Dedicated CinemachineCamera with no Follow, LookAt or procedural components; this component moves it to each room's shot. Start it at priority 0.")]
    [SerializeField] private CinemachineCamera _overviewCamera;
    [Tooltip("Lowest priority the overview camera takes; it always goes above the live camera.")]
    [SerializeField, Min(1)] private int _minimumPriority = DefaultMinimumPriority;
    [Tooltip("Seconds between the press and the camera blend, with the player already held (the drone flies off-screen meanwhile). 0 = blend at once.")]
    [SerializeField, Min(0f)] private float _preEnterDelay = DefaultPreEnterDelay;
    [Tooltip("Log why a toggle press was ignored (room not found, incompatible state) also in release builds. The Editor and development builds always log it.")]
    [SerializeField] private bool _debugLogs = false;
    [Tooltip("Color everything outside the room fades to (sky, fog, background). Needs the Room Overview Blackout full screen pass on the URP renderer.")]
    [SerializeField] private Color _outsideColor = Color.black;

    private readonly RoomOverviewStateMachine _machine = new RoomOverviewStateMachine();
    private readonly ShadowsOnlyRendererOverride _occlusion = new ShadowsOnlyRendererOverride();
    private readonly RoomOverviewOutsideMask _outsideMask = new RoomOverviewOutsideMask();
    // Reused on each entry: the room's visible boxes handed to the outside mask.
    private readonly List<Matrix4x4> _visibleBoxes = new List<Matrix4x4>(RoomOverviewFramingRules.MaxRoomBoxes);
    private readonly List<Bounds> _visibleBounds = new List<Bounds>(RoomOverviewFramingRules.MaxRoomBoxes);
    // Owners that keep the overview from being entered (e.g. the drone while it flies back down).
    private readonly HashSet<object> _entryBlockers = new HashSet<object>();

    private PlayerController _player;
    private InputHandler _playerInput;
    private InputAction _toggleAction;
    private LevelLoader _levelLoader;
    private RoomOverviewConfig _activeRoom;

    private CinemachineCore.GetBlendOverrideDelegate _ownBlendOverride;
    private CinemachineCore.GetBlendOverrideDelegate _previousBlendOverride;
    private bool _blendOverrideActive;
    private PendingBlend _pendingBlend = PendingBlend.None;
    private CinemachineBlendDefinition _pendingBlendDefinition;
    private int _pendingBlendFrame;

    /// <summary>Raised on every state change (HUD, audio, analytics).</summary>
    public event Action<RoomOverviewState> StateChanged;

    public RoomOverviewState State => _machine.State;
    public bool IsActive => _machine.IsActive;

    /// <summary>Seconds of <see cref="RoomOverviewState.PreparingOverview"/> before the camera blend starts.</summary>
    public float PreEnterDuration => _preEnterDelay;

    /// <summary>Length in seconds of the running phase (preparation, blend in or blend out); 0 when none runs.</summary>
    public float TransitionDuration => _machine.TransitionDuration;

    /// <summary>
    /// Refuses new entries into the overview until every owner that added a blocker removes it.
    /// Doesn't affect an overview already running. Adding the same owner twice is a no-op.
    /// </summary>
    public void AddEntryBlocker(object owner)
    {
        if (owner == null) return;
        _entryBlockers.Add(owner);
    }

    public void RemoveEntryBlocker(object owner)
    {
        if (owner == null) return;
        _entryBlockers.Remove(owner);
    }

    /// <summary>The scene's controller; null when the scene has no Room Overview Mode.</summary>
    public static RoomOverviewController Instance { get; private set; }

    /// <summary>
    /// True while the player stands inside an available room's volume, whatever the player is
    /// doing (airborne, dashing, in a dialogue...). Says where the overview exists, not whether a
    /// press would enter it now. Walks the room volumes: poll it at an interval, not every frame.
    /// </summary>
    public bool IsPlayerInOverviewRoom
    {
        get
        {
            if (_player == null) return false;
            RoomOverviewConfig room = RoomOverviewConfig.FindRoomAt(_player.transform.position);
            return room != null && room.IsAvailable;
        }
    }

    private float OutputAspect =>
        _brain != null && _brain.OutputCamera != null && _brain.OutputCamera.aspect > 0f
            ? _brain.OutputCamera.aspect
            : FallbackAspect;

    private float DeltaTime => _brain != null && _brain.IgnoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;

    #region LIFECYCLE
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else if (Instance != this)
            Debug.LogWarning($"[{nameof(RoomOverviewController)}] '{name}': another controller ('{Instance.name}') is already the Instance; only one per scene is expected.", this);

        if (_overviewCamera == null)
        {
            Debug.LogError($"[{nameof(RoomOverviewController)}] '{name}': assign the overview CinemachineCamera; the mode stays off.", this);
        }
        else
        {
            if (_overviewCamera.Follow != null || _overviewCamera.LookAt != null)
                Debug.LogWarning($"[{nameof(RoomOverviewController)}] '{_overviewCamera.name}' has a Follow/LookAt target; the overview camera must be static.", _overviewCamera);

            _overviewCamera.Priority = InactivePriority;
        }

        // The Brain is resolved in Start, not here: Cinemachine only lists brains after their
        // OnEnable, which may not have run yet during this Awake.
        _ownBlendOverride = OverrideBlend;
    }

    /// <summary>
    /// The assigned Brain, or the one that drives the overview camera. Searched lazily because
    /// brains register themselves in OnEnable. True when there is one.
    /// </summary>
    private bool TryResolveBrain()
    {
        if (_brain != null) return true;
        if (_overviewCamera != null) _brain = CinemachineCore.FindPotentialTargetBrain(_overviewCamera);
        return _brain != null;
    }

    private void OnEnable()
    {
        _previousBlendOverride = CinemachineCore.GetBlendOverride;
        CinemachineCore.GetBlendOverride = _ownBlendOverride;
        _blendOverrideActive = true;
    }

    private void OnDisable()
    {
        ForceRestore();

        // Only unhook if nobody chained after us; otherwise stay in the chain as a pass-through.
        if (CinemachineCore.GetBlendOverride == _ownBlendOverride)
        {
            CinemachineCore.GetBlendOverride = _previousBlendOverride;
            _previousBlendOverride = null;
        }
        _blendOverrideActive = false;
    }

    private void Start()
    {
        if (_overviewCamera != null && !TryResolveBrain())
            Debug.LogError($"[{nameof(RoomOverviewController)}] '{name}': no active CinemachineBrain drives '{_overviewCamera.name}' (check the main camera's Brain and the camera's Output Channel). Assign it in 'Brain' or the mode stays off.", this);

        _player = PlayerController.Instance;
        if (_player != null)
        {
            _playerInput = _player.InputHandler;
            _player.OnDied += ForceRestore;
        }
        else
        {
            Debug.LogError($"[{nameof(RoomOverviewController)}] '{name}': no PlayerController in the scene; the mode stays off.", this);
        }

        if (InputManager.Instance != null) _toggleAction = InputManager.Instance.toggleRoomOverviewInput;
        if (_toggleAction != null) _toggleAction.performed += OnTogglePerformed;
        else Debug.LogError($"[{nameof(RoomOverviewController)}] '{name}': no ToggleRoomOverview action; the mode can't be toggled.", this);

        // A scene change mid-overview must not leave the player held or a ceiling hidden.
        _levelLoader = LevelLoader.Instance;
        if (_levelLoader != null) _levelLoader.OnLoading += ForceRestore;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (_toggleAction != null) _toggleAction.performed -= OnTogglePerformed;
        if (_player != null) _player.OnDied -= ForceRestore;
        // LevelLoader survives scene changes: a stale subscription would point to a destroyed controller.
        if (_levelLoader != null) _levelLoader.OnLoading -= ForceRestore;
    }

    private void Update()
    {
        if (!_machine.IsActive) return;

        if (_machine.State != RoomOverviewState.ExitingOverview && IsInterrupted())
        {
            if (_machine.State == RoomOverviewState.PreparingOverview)
            {
                CancelPreparation();
                return;
            }
            BeginExit(allowFromEntering: true);
        }

        bool completed = _machine.Tick(DeltaTime);
        UpdateOutsideMask();
        if (completed) OnTransitionCompleted();
    }

    // Fades the outside with the same curve as the camera blend. Allocation-free per frame.
    private void UpdateOutsideMask()
    {
        if (!_outsideMask.IsActive || _activeRoom == null) return;

        AnimationCurve curve = _activeRoom.BlendCurve;
        float amount = _machine.OverviewAmount;
        // Whole objects only once fully in: until then the blackout pass is still fading them.
        bool fullyIn = _machine.State == RoomOverviewState.Overview;
        _outsideMask.SetAmount(curve != null ? curve.Evaluate(amount) : amount, fullyIn);
    }
    #endregion

    #region TOGGLE
    private void OnTogglePerformed(InputAction.CallbackContext _)
    {
        switch (_machine.State)
        {
            case RoomOverviewState.Normal:
                TryEnter();
                break;
            case RoomOverviewState.Overview:
                BeginExit(allowFromEntering: false);
                break;
            default:
                // Entering/Exiting: a transition is running; presses are ignored until it ends.
                Log("transition in progress");
                break;
        }
    }

    private void TryEnter()
    {
        if (!CanEnter(out string reason))
        {
            Log(reason);
            return;
        }

        RoomOverviewConfig room = RoomOverviewConfig.FindRoomAt(_player.transform.position);
        if (room == null || !room.IsAvailable)
        {
            Log(room == null ? "the player is in no room volume" : $"overview unavailable in '{room.name}'");
            return;
        }

        // The player is held from the press; the camera only moves once the preparation ends.
        if (!_machine.TryBeginPrepare(_preEnterDelay, room.EnterDuration)) return;

        _activeRoom = room;
        _playerInput.AddGameplayBlocker(this);

        StateChanged?.Invoke(_machine.State);
    }

    // End of PreparingOverview: hides the room's occluders and blends into the overview camera.
    private void StartEnterBlend()
    {
        RoomOverviewConfig room = _activeRoom;
        if (room == null || _overviewCamera == null || _brain == null)
        {
            Debug.LogWarning($"[{nameof(RoomOverviewController)}] '{name}': room, camera or Brain lost during the preparation; overview cancelled.", this);
            _machine.Reset();
            ReleasePlayerAndRoom();
            return;
        }

        ApplyShot(room.ComputeShot(OutputAspect));
        _occlusion.Apply(room.HiddenDuringOverview);
        if (room.HideOutsideRoom)
        {
            room.GetVisibleArea(_visibleBoxes, _visibleBounds);
            _outsideMask.Begin(_visibleBoxes, _visibleBounds, _outsideColor);
        }

        // Override first: the Brain creates the blend on its next update after the priority change.
        RequestBlend(PendingBlend.Enter, room.EnterDuration, room.BlendCurve);
        _overviewCamera.Priority = Mathf.Max(_minimumPriority, LivePriority() + 1);
    }

    // Interrupted before the camera moved: nothing to blend back, only the hold to release.
    private void CancelPreparation()
    {
        if (!_machine.TryCancelPrepare()) return;

        ReleasePlayerAndRoom();
        StateChanged?.Invoke(_machine.State);
    }

    private void BeginExit(bool allowFromEntering)
    {
        float duration = _activeRoom != null ? _activeRoom.ExitDuration : 0f;
        if (!_machine.TryBeginExit(duration, allowFromEntering)) return;

        AnimationCurve curve = _activeRoom != null ? _activeRoom.BlendCurve : null;
        RequestBlend(PendingBlend.Exit, duration, curve);
        if (_overviewCamera != null) _overviewCamera.Priority = InactivePriority;

        StateChanged?.Invoke(_machine.State);
    }

    private void OnTransitionCompleted()
    {
        // PreparingOverview just ended: start the blend in.
        if (_machine.State == RoomOverviewState.EnteringOverview)
        {
            StartEnterBlend();
            StateChanged?.Invoke(_machine.State);
            return;
        }

        ClearPendingBlend();

        // Control comes back only when the blend back has finished.
        if (_machine.State == RoomOverviewState.Normal) ReleasePlayerAndRoom();

        StateChanged?.Invoke(_machine.State);
    }

    /// <summary>
    /// Back to the gameplay camera at once (cut), player released: death, scene load, teardown.
    /// Safe to call in any state.
    /// </summary>
    public void ForceRestore()
    {
        if (!_machine.IsActive) return;

        // The camera hasn't moved yet: requesting a cut could hijack another system's blend.
        if (_machine.State == RoomOverviewState.PreparingOverview)
        {
            CancelPreparation();
            return;
        }

        RequestBlend(PendingBlend.Exit, 0f, null);
        if (_overviewCamera != null) _overviewCamera.Priority = InactivePriority;

        _machine.Reset();
        ReleasePlayerAndRoom();
        StateChanged?.Invoke(_machine.State);
    }

    private void ReleasePlayerAndRoom()
    {
        // Reverse order of application: a ceiling outside the box was set ShadowsOnly by the
        // occlusion list first, so the outside mask stored ShadowsOnly as its "original" mode.
        _outsideMask.End();
        _occlusion.Restore();
        if (_playerInput != null) _playerInput.RemoveGameplayBlocker(this);
        _activeRoom = null;
    }
    #endregion

    #region STATE CHECKS
    private bool CanEnter(out string reason)
    {
        reason = null;

        if (_overviewCamera == null || !TryResolveBrain()) reason = "missing Brain or overview camera";
        else if (_entryBlockers.Count > 0) reason = "entry blocked (drone still flying back)";
        else if (_player == null || _playerInput == null) reason = "no player";
        else if (_player.IsDead) reason = "player dead / respawning";
        else if (!_player.CanMove) reason = "another system holds the player";
        else if (_playerInput.IsGameplayBlocked) reason = "gameplay input blocked by another system";
        else if (_player.IsDashing) reason = "dashing";
        else if (!_player.CC.enabled || !_player.IsGroundedWithCoyoteTime) reason = "not grounded";
        else if (IsInExclusivePlayerState()) reason = "teleport, dissolve or cinematic in progress";
        else if (IsCinematicPlaying()) reason = "cinematic playing";
        else if (IsDialogueBlockingMovement()) reason = "dialogue blocks movement";

        return reason == null;
    }

    // Something that must own the player started meanwhile (dialogue, cinematic, inspection,
    // teleport, reactor sequence): give the view back to it.
    private bool IsInterrupted()
    {
        return _player == null || _player.IsDead || !_player.CanMove || IsInExclusivePlayerState()
               || IsCinematicPlaying() || IsDialogueBlockingMovement();
    }

    private bool IsInExclusivePlayerState()
    {
        IPlayerState state = _player.StateMachine?.CurrentState;
        return state is PlayerTeleportState || state is PlayerDissolvingState || state is PlayerCinematicState;
    }

    private static bool IsCinematicPlaying() =>
        CinematicManager.Instance != null && CinematicManager.Instance.IsPlayingCinematic();

    private static bool IsDialogueBlockingMovement() =>
        DialogueManager.Instance != null && DialogueManager.Instance.IsMovementBlocked;
    #endregion

    #region CAMERA
    private void ApplyShot(RoomOverviewShot shot)
    {
        _overviewCamera.transform.SetPositionAndRotation(shot.Position, shot.Rotation);

        LensSettings lens = _overviewCamera.Lens;
        if (shot.Orthographic)
        {
            lens.ModeOverride = LensSettings.OverrideModes.Orthographic;
            lens.OrthographicSize = shot.OrthographicSize;
        }
        else
        {
            // None = the output camera's projection (perspective in this project).
            lens.ModeOverride = LensSettings.OverrideModes.None;
            lens.FieldOfView = shot.FieldOfView;
        }
        _overviewCamera.Lens = lens;

        // It was parked elsewhere for another room: don't damp from that stale pose.
        _overviewCamera.PreviousStateIsValid = false;
    }

    private int LivePriority()
    {
        var live = _brain.ActiveVirtualCamera as CinemachineVirtualCameraBase;
        if (live == null || live == _overviewCamera) return InactivePriority;
        return live.Priority.Value;
    }

    private void RequestBlend(PendingBlend kind, float duration, AnimationCurve curve)
    {
        _pendingBlend = kind;
        _pendingBlendFrame = Time.frameCount;

        if (duration <= 0f)
        {
            _pendingBlendDefinition = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
            return;
        }

        _pendingBlendDefinition = curve != null
            ? new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Custom, duration) { CustomCurve = curve }
            : new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, duration);
    }

    private void ClearPendingBlend() => _pendingBlend = PendingBlend.None;

    private CinemachineBlendDefinition OverrideBlend(
        ICinemachineCamera fromCamera, ICinemachineCamera toCamera, CinemachineBlendDefinition defaultBlend, UnityEngine.Object owner)
    {
        CinemachineBlendDefinition blend = _previousBlendOverride != null
            ? _previousBlendOverride(fromCamera, toCamera, defaultBlend, owner)
            : defaultBlend;

        if (!_blendOverrideActive || _pendingBlend == PendingBlend.None || _brain == null || owner != _brain) return blend;

        if (Time.frameCount - _pendingBlendFrame > PendingBlendFrameWindow)
        {
            ClearPendingBlend();
            return blend;
        }

        // Enter: the blend into the overview camera. Exit: the Brain's blend out of it, towards
        // whatever is live (from may be a mid-blend snapshot if an entry was interrupted).
        bool intoOverview = ReferenceEquals(toCamera, _overviewCamera);
        bool matches = _pendingBlend == PendingBlend.Enter ? intoOverview : !intoOverview;
        if (!matches) return blend;

        ClearPendingBlend();
        return _pendingBlendDefinition;
    }
    #endregion

    private void Log(string reason)
    {
        // Only on a press, never per frame: a silent refusal is what makes the mode look broken.
        if (_debugLogs || Debug.isDebugBuild)
            Debug.Log($"[{nameof(RoomOverviewController)}] Toggle ignored: {reason}.", this);
    }
}
