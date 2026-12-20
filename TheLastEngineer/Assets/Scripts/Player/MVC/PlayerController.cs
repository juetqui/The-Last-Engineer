using System;
using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class PlayerController : MonoBehaviour, IMovablePassenger, ILaserReceptor
{
    #region Variables
    // Longest the respawn stays covered waiting for the player to land, or for the camera.
    private const float MaxRespawnReadyWait = 1f;

    public static PlayerController Instance = null;


    [Header("Data & MVC")]
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private Renderer _renderer;
    [SerializeField] private ParticleSystem _walkPS, _orbitPS, _defaultPS, _corruptedPS, _teleportPS;
    [SerializeField] private AudioSource _walkSource, _fxSource;
    [Tooltip("Camera used when the scene has no RoomCameraSwitcher (single-camera levels).")]
    [SerializeField] private FollowController _followController;
    [Tooltip("Optional. With one camera per room, movement and respawn follow the switcher's live camera.")]
    [SerializeField] private RoomCameraSwitcher _cameraSwitcher;
    [Tooltip("Esfera grande (Range = Far): solo Glitcheable e Intangible.")]
    [SerializeField] private PlayerInteractionDetector _interactionDetector;
    [Tooltip("Esfera chica (Range = Near): el resto de los interactuables.")]
    [SerializeField] private PlayerInteractionDetector _nearInteractionDetector;
    [Tooltip("Esfera de teleports (Range = Teleport): solo PlatformTeleport.")]
    [SerializeField] private PlayerInteractionDetector _teleportInteractionDetector;
    
    [Header("Debug")]
    [SerializeField] private bool debug = false;

    public CharacterController CC { get; private set; }
    private Collider _collider = default;
    private CapsuleCollider _capsule = default;
    private Animator _animator = default;

    public Action<float, float> OnDash;
    public Action<IInteractable> OnInteractableSelected;
    public Action OnPlayerFell;
    public Action OnDied;
    // Same moment as OnDied, with the cause (Teleport too: listeners filter what they need).
    public Action<CauseOfDeath> OnDiedBy;
    public Action OnRespawned;
    public Action<Glitcheable> OnGlitcheableInArea;
    public Action<float> OnDissolving;
    public Action OnTeleported;

    public Action<IInteractable> OnInteractableDetected;
    // Every frame, like OnInteractableDetected: the Glitcheable or Intangible that Set or Take can
    // swap with the node in hand, or null if there is none.
    public Action<IGlitchSwapTarget> OnSwapTargetDetected;

    // Cinematic Events
    public Action<Transform, LayerMask, bool> OnCinematicSetupRequested; // parent, cinematicLayer, storeCCState
    public Action<LayerMask, bool> OnCinematicRestoreRequested; // defaultLayer, ccWasEnabled

    // --- Internals
    private PlayerModel _model;
    public PlayerView View { get; private set; }
    public PlayerStateMachine StateMachine { get; private set; }
    
    private InputHandler _input;
    private PlayerNodeHandler _nodeHandler;
    private CinemachineImpulseSource _impulse;
    private InteractableHandler _interactableHandler;
    private LineOfSightChecker _obstruction;
    private PlayerIntangibilityHandler _intangibility;

    private Vector2 _move = Vector2.zero;
    private float _currentSpeed;
    private bool _isDead = false, _canMove = true;

    private Vector3 _checkPointPos;
    // Room camera of the last checkpoint; null keeps the live camera on respawn.
    private CinemachineCamera _checkPointCamera;
    private int _checkPointCameraPriority = RoomCameraSwitcher.DefaultActivePriority;
    // Direction the camera looks along on respawn; zero keeps the current yaw.
    private Vector3 _checkPointViewDirection;
    private readonly CameraBasisHold _cameraBasisHold = new CameraBasisHold();
    private Vector3 _teleportPos;
    // Camera whose dead zone is collapsed while the player travels between teleport platforms;
    // kept so the same camera is restored even if the live one changes mid-teleport.
    private CameraDeadzoneOverride _teleportDeadzone;
    private bool _warnedMissingDeadzoneOverride;
    private Coroutine _respawnRoutine;
    private Glitcheable _lastNearestGlitcheable;
    // Cached method group: ResolveSwapHudTarget runs every frame.
    private Func<IGlitchSwapTarget, bool> _canSwapFilter;

    public bool IsDead { get { return _isDead; } }
    // Read-only views for systems that must not start while another one holds the player
    // (Room Overview Mode). CanMove is the shared SetCanMove flag (cinematic, dialogue, inspection).
    public bool CanMove => _canMove;
    public bool IsDashing => _model != null && _model.IsDashing;
    public bool IsGroundedWithCoyoteTime => _model != null && _model.IsGroundedWithCoyoteTime;
    public InputHandler InputHandler => _input;
    public Vector3 TeleportPos {  get { return _teleportPos; } }
    public PlayerNodeHandler NodeHandler => _nodeHandler;
    public PlayerData Data => _playerData;

    private FollowController ActiveFollow =>
        _cameraSwitcher != null && _cameraSwitcher.ActiveFollow != null ? _cameraSwitcher.ActiveFollow : _followController;

    // Derived from the node in hand on every read (no cached copy): a phased Intangible laser lets
    // the player through only while this is true, and kills on the first raycast after it turns false.
    public bool IsIntangible => _nodeHandler != null && _nodeHandler.HasNode && _nodeHandler.CurrentLevel == GlitchState.Intangible;

    // The player's only solid colliders are the root's CharacterController and CapsuleCollider; the
    // rest are triggers. Compared by reference so per-frame raycasts need no GetComponent.
    public bool IsOwnCollider(Collider coll) => coll != null && (coll == CC || coll == _capsule);
    #endregion

    private void Awake()
    {
        if (Instance == null) Instance = this;
        
        CC = GetComponent<CharacterController>();
        _collider = GetComponent<Collider>();
        _animator = GetComponent<Animator>();
        
        _input = GetComponent<InputHandler>();
        _nodeHandler = GetComponent<PlayerNodeHandler>();
        _impulse = GetComponent<CinemachineImpulseSource>();

        _obstruction = new LineOfSightChecker(_playerData.wallMask, _playerData.losHeightOffset, _playerData.losEndMargin);
        _interactableHandler = new InteractableHandler();

        // El detector es el dueño del LOS: lo recalcula por frame y publica el resultado en el
        // handler, que solo cachea el flag.
        if (_interactionDetector != null)
            _interactionDetector.Initialize(_interactableHandler, this, _obstruction,
                _playerData.interactionRadius, _playerData.losCheckInterval, _playerData.losDebounceTime);

        // Mismo handler para todos: cada detector filtra por IInteractable.Range, así que nunca
        // fichan el mismo interactuable.
        if (_nearInteractionDetector != null)
            _nearInteractionDetector.Initialize(_interactableHandler, this, _obstruction,
                _playerData.closeInteractionRadius, _playerData.losCheckInterval, _playerData.losDebounceTime);
        else
            Debug.LogWarning("PlayerController: falta asignar _nearInteractionDetector; nodos y conexiones no se van a detectar.", this);

        if (_teleportInteractionDetector != null)
            _teleportInteractionDetector.Initialize(_interactableHandler, this, _obstruction,
                _playerData.TeleportInteractionRadius, _playerData.losCheckInterval, _playerData.losDebounceTime);
        else
            Debug.LogWarning("PlayerController: falta asignar _teleportInteractionDetector; los teleports no se van a detectar.", this);

        _model = new PlayerModel(CC, transform, _playerData, _collider);
        View = new PlayerView(gameObject, _renderer, _walkPS, _orbitPS, _animator, _walkSource, _fxSource, _playerData, _defaultPS, _corruptedPS, _teleportPS);

        // CapsuleCollider explícito: GetComponent<Collider>() puede devolver el propio CharacterController.
        _capsule = GetComponent<CapsuleCollider>();
        _intangibility = new PlayerIntangibilityHandler(CC, _capsule, _nodeHandler, _playerData);

        _checkPointPos = transform.position;

        // No tiene campos serializados: resuelve todo desde este controller, así que se puede
        // agregar en runtime y no hace falta cablearlo en el prefab del jugador.
        if (GetComponent<GlitchTransferHandler>() == null) gameObject.AddComponent<GlitchTransferHandler>();
    }
    public void SetVerticalPlatform(bool bul)
    {
        _model.SetVerticalPlatform(bul);
    }
    private void Start()
    {
        _currentSpeed = _playerData.moveSpeed;
        View.OnStart();

        StateMachine = new PlayerStateMachine(this, _nodeHandler);

        HookInputs(true);
        _intangibility.Enable();

        OnDied += _input.DisableInputs;
        OnRespawned += _input.EnableInputs;

        if (_cameraSwitcher != null)
            _cameraSwitcher.ActiveCameraChanged += HandleCameraChanged;

        if (LevelLoader.Instance != null)
        {
            LevelLoader.Instance.OnLoading += _input.DisableInputs;
            LevelLoader.Instance.OnLoading += CancelRespawn;
        }

        // Subscribe to cinematic events
        OnCinematicSetupRequested += HandleCinematicSetup;
        OnCinematicRestoreRequested += HandleCinematicRestore;

        // Subscribe to CinematicManager events for state transitions
        if (CinematicManager.Instance != null)
        {
            CinematicManager.Instance.OnRequestEnterCinematicState += HandleEnterCinematicState;
            CinematicManager.Instance.OnRequestExitCinematicState += HandleExitCinematicState;
        }
    }

    private void Update()
    {
        var mv3 = GetMovement3D();
        ResolveCameraBasis(mv3, out var camForward, out var camRight);
        var actualMovement = _model.OnUpdate(mv3, camForward, camRight, _currentSpeed);

        View.Walk(actualMovement, _model.SpeedFraction);
        StateMachine.Tick();
        _intangibility.Tick();

        GetClosestGlitcheable();
        
        // Dos señales separadas porque son dos HUDs que conviven: el de Interact (nodo, conexión) y
        // el de Set/Take. Si el glitcheable fuera un fallback de la misma señal, un nodo cercano
        // taparía las acciones de glitch que el jugador sí puede hacer.
        OnInteractableDetected?.Invoke(_interactableHandler.GetInteractable(_nodeHandler, transform.position));
        OnSwapTargetDetected?.Invoke(ResolveSwapHudTarget());
    }

    private void OnDestroy()
    {
        _model?.StopTweens();

        _lastNearestGlitcheable = null;
        HookInputs(false);
        _intangibility?.Disable();

        if (_cameraSwitcher != null)
            _cameraSwitcher.ActiveCameraChanged -= HandleCameraChanged;

        // El LevelLoader sobrevive al cambio de escena: si no desuscribimos,
        // quedan delegates apuntando a players ya destruidos.
        if (LevelLoader.Instance != null)
        {
            LevelLoader.Instance.OnLoading -= CancelRespawn;
            if (_input != null) LevelLoader.Instance.OnLoading -= _input.DisableInputs;
        }

        // Unsubscribe from cinematic events
        OnCinematicSetupRequested -= HandleCinematicSetup;
        OnCinematicRestoreRequested -= HandleCinematicRestore;

        // Unsubscribe from CinematicManager events
        if (CinematicManager.Instance != null)
        {
            CinematicManager.Instance.OnRequestEnterCinematicState -= HandleEnterCinematicState;
            CinematicManager.Instance.OnRequestExitCinematicState -= HandleExitCinematicState;
        }
    }

    #region INPUTS MANAGEMENT
    private void HookInputs(bool enable)
    {
        if (_input == null) return;

        if (enable)
        {
            _input.OnMove += OnMove;
            _input.OnDash += OnDashPressed;
            _input.OnInteractStart += OnInteractPressed;
            _input.OnInteractCancel += OnInteractCanceled;
            _input.OnCancelSelect += OnCancelSelect;

            if (debug) _input.OnDebug += OnDebug;
        }
        else
        {
            _input.OnMove -= OnMove;
            _input.OnDash -= OnDashPressed;
            _input.OnInteractStart -= OnInteractPressed;
            _input.OnInteractCancel -= OnInteractCanceled;
            _input.OnCancelSelect -= OnCancelSelect;

            if (debug) _input.OnDebug -= OnDebug;
        }
    }
    private void OnMove(Vector2 mv) => _move = _isDead || !_canMove ? Vector2.zero : mv;
    private void OnDashPressed()
    {
        if (_model.CanDashWithCoyoteTime() && !_isDead)
        {
            InputManager.Instance.RumblePulse(
                _playerData.lowRumbleFrequency,
                _playerData.highRumbleFrequency,
                _playerData.rumbleDuration);

            var dashInput = GetMovement3D();
            var dashDir = Vector3.zero;

            if (dashInput == Vector3.zero)
            {
                dashInput = transform.forward;
            }
            else
            {
                ResolveCameraBasis(dashInput, out var camForward, out var camRight);
                dashDir = (camForward * dashInput.z + camRight * dashInput.x).normalized;
            }

            StartCoroutine(_model.Dash(dashDir));

            _impulse.GenerateImpulseWithForce(_playerData.testForce);
            View.DashSound();
            OnDash?.Invoke(_playerData.dashDuration, _playerData.dashCD);
            StartCoroutine(_model.DashCD());
        }
    }

    private void OnInteractPressed()
    {
        if (!CC.isGrounded || _model.IsDashing) return;

        var target = _interactableHandler.GetInteractable(_nodeHandler, transform.position);

        if (target == null)
            View.PlayErrorSound(_playerData.emptyHand);

        StateMachine.CurrentState?.HandleInteraction(target);
        OnInteractableSelected?.Invoke(target);
    }

    private void OnInteractCanceled()
    {
        StateMachine.CurrentState?.Cancel();
    }

    private void OnCancelSelect()
    {
        // UI/Cancel is also live during dialogues, in scenes that may have no inspection system.
        if (InspectionSystem.Instance == null || !InspectionSystem.Instance.CanRotate) return;

        OnInteractableSelected?.Invoke(null);
    }

    private void OnDebug() => LevelLoader.Instance.PerformDebug();

    // Camera-relative basis for movement and dash: the live camera's, or the previous room camera's
    // while the player keeps holding the direction they crossed the room trigger with.
    private void ResolveCameraBasis(Vector3 input, out Vector3 forward, out Vector3 right)
    {
        FollowController follow = ActiveFollow;
        if (follow == null)
        {
            forward = Vector3.forward;
            right = Vector3.right;
            return;
        }

        follow.GetCameraBasis(out var cameraForward, out var cameraRight);
        _cameraBasisHold.Resolve(input, cameraForward, cameraRight,
            _playerData.CameraHoldReleaseThreshold, _playerData.CameraHoldRetargetAngle, out forward, out right);
    }

    private void HandleCameraChanged(FollowController previous, FollowController current)
    {
        if (previous == null) return;

        previous.GetCameraBasis(out var previousForward, out var previousRight);
        _cameraBasisHold.OnCameraChanged(previousForward, previousRight, GetMovement3D(), _playerData.CameraHoldReleaseThreshold);
    }

    private Vector3 GetMovement3D()
    {
        if (_isDead || !_canMove) return Vector3.zero;

        return new Vector3(_move.x, 0f, _move.y);
    }

    private void CheckInteractionOutcome(Glitcheable g)
    {
        View.PlayErrorSound(_playerData.emptyHand);
    }

    public bool CheckForWalls()
    {
        Vector3 rayPos = new(transform.position.x, transform.position.y + 2f, transform.position.z);
        return Physics.Raycast(rayPos, transform.forward, _playerData.maxWallDist, _playerData.wallMask);
    }
    #endregion

    #region STATE MACHINE API
    public void PickUpNode(NodeController node) => _nodeHandler.Pick(node);
    public void ReleaseNode() => _nodeHandler.Release();
    public void DropNode() => _nodeHandler.Release(true);
    public float GetHoldInteractionTime() => _playerData.holdInteractionTime;
    public void AddInteractable(IInteractable interactable) => _interactableHandler.Add(interactable);

    // Delega en el detector: es el único que puede sacar el interactuable de la lista Y del set
    // de colliders solapados a la vez. Sacarlo solo del handler lo deja imposible de re-registrar.
    public void RemoveInteractable(IInteractable interactable)
    {
        var detector = DetectorFor(interactable);

        if (detector != null) detector.Forget(interactable);
        else _interactableHandler.Remove(interactable);
    }

    // Re-anuncia un interactuable que se movió o reactivó su collider dentro del radio.
    public void RescanInteractable(IInteractable interactable, Collider coll)
    {
        var detector = DetectorFor(interactable);
        if (detector != null) detector.Rescan(interactable, coll);
    }

    // Cada interactuable lo registra un solo detector, el de su categoría.
    private PlayerInteractionDetector DetectorFor(IInteractable interactable)
    {
        if (interactable == null) return null;

        if (_nearInteractionDetector != null && _nearInteractionDetector.Accepts(interactable))
            return _nearInteractionDetector;

        if (_interactionDetector != null && _interactionDetector.Accepts(interactable))
            return _interactionDetector;

        if (_teleportInteractionDetector != null && _teleportInteractionDetector.Accepts(interactable))
            return _teleportInteractionDetector;

        return null;
    }

    // Solo distancia al radio de la esfera grande: ignora línea de visión y registro.
    public bool IsInInteractionRange(Collider coll)
        => _interactionDetector != null && _interactionDetector.IsInRange(coll);

    // Estado cacheado por el detector: sigue en rango y con línea de visión despejada. Lo consultan
    // los estados del jugador para cortar una interacción en curso si aparece una pared en el medio
    // o si el objetivo se va (el Glitcheable se mueve mientras se lo mantiene apretado).
    public bool IsInteractableAvailable(IInteractable interactable)
        => _interactableHandler == null || _interactableHandler.IsSelectable(interactable);
    public void SetPos(Vector3 targetPos) => _model.SetPos(targetPos);
    public void SetTeleport(Vector3 targetPos) => _teleportPos = targetPos;
    public void GetClosestGlitcheable()
    {
        var nearest = _interactableHandler.GetClosest<Glitcheable>(transform.position);

        if (nearest == _lastNearestGlitcheable) return;

        _lastNearestGlitcheable = nearest;
        OnGlitcheableInArea?.Invoke(nearest);
    }
    // Lo usa GlitchTransferHandler: el objetivo de Set/Take se resuelve con la misma lista y el
    // mismo chequeo de linea de vision que el resto de la interaccion.
    public IGlitchSwapTarget FindTransferTarget(Func<IGlitchSwapTarget, bool> filter)
        => _interactableHandler.GetClosest(transform.position, filter);

    // The closest target the node in hand can Set into or Take from. If neither works nothing is
    // shown, so the HUD never promises a swap the button can't do.
    private IGlitchSwapTarget ResolveSwapHudTarget()
    {
        if (_nodeHandler.CurrentGlitch == null) return null;

        _canSwapFilter ??= CanSwapWithNodeInHand;
        return _interactableHandler.GetClosest(transform.position, _canSwapFilter);
    }

    private bool CanSwapWithNodeInHand(IGlitchSwapTarget target)
    {
        var node = _nodeHandler.CurrentGlitch;

        return GlitchTransferManager.PreviewSet(node, target) == GlitchTransferResult.Swapped ||
               GlitchTransferManager.PreviewTake(node, target) == GlitchTransferResult.Swapped;
    }
    public void Dissolving(float timer) => OnDissolving?.Invoke(timer);
    public void SetCinematicMovement(Vector3 direction) => _model.SetCinematicMovement(direction);
    public void ClearCinematicMovement() => _model.ClearCinematicMovement();
    public bool IsInCinematicMode() => _model.IsInCinematicMode();
    public void SetCollisions(bool setCollider)
    {
        _canMove = setCollider;
        _model.SetGravity(setCollider);

        if (setCollider)
        {
            _input.EnableInputs();
            gameObject.layer = Mathf.RoundToInt(Mathf.Log(_playerData.defaultLayer.value, 2));
        }
        else
        {
            _input.DisableInputs();
            gameObject.layer = Mathf.RoundToInt(Mathf.Log(_playerData.teleportLayer.value, 2));
        }
    }
    public void StartTeleport()
    {
        _model.StartTeleport(_teleportPos, 0.25f);
    }
    public void Teleport()
    {
        if (!_model.Teleport()) return;

        // The camera is still catching up (composer damping): the dead zone comes back once it has
        // centered the player, not right now.
        if (_teleportDeadzone != null)
            _teleportDeadzone.RestoreWhenSettled();
        _teleportDeadzone = null;

        OnTeleported?.Invoke();
    }

    // Called when a teleport is confirmed: the camera follows the player with no dead zone until
    // the position transition ends.
    public void BeginTeleportCamera()
    {
        EndTeleportCamera();

        FollowController follow = ActiveFollow;
        if (follow == null || !follow.TryGetComponent(out _teleportDeadzone))
        {
            _teleportDeadzone = null;
            if (!_warnedMissingDeadzoneOverride)
            {
                _warnedMissingDeadzoneOverride = true;
                Debug.LogWarning($"[{nameof(PlayerController)}] The live camera has no {nameof(CameraDeadzoneOverride)}; teleport keeps its dead zone.", this);
            }
            return;
        }

        _teleportDeadzone.Suspend();
    }

    // Restores at once (death, a new teleport). Safe to call with no teleport in progress.
    public void EndTeleportCamera()
    {
        if (_teleportDeadzone != null)
            _teleportDeadzone.Restore();

        _teleportDeadzone = null;
    }
    public void PlayTeleportPS() => View.TeleportPS();
    public void PlayTeleportDissolveSound() => View.TeleportDissolveSound();
    public void PlayTeleportReintegrateSound() => View.TeleportReintegrateSound();
    #endregion

    #region CINEMATIC MANAGEMENT
    private void HandleCinematicSetup(Transform parentObject, LayerMask cinematicLayer, bool storeCCState)
    {
        if (parentObject != null)
            transform.SetParent(parentObject);

        if (storeCCState) CC.enabled = false;

        var cinematicLayerIndex = Mathf.RoundToInt(Mathf.Log(cinematicLayer.value, 2));
        gameObject.layer = cinematicLayerIndex;
    }

    private void HandleCinematicRestore(LayerMask defaultLayer, bool ccWasEnabled)
    {
        transform.SetParent(null);
        CC.enabled = ccWasEnabled;

        var defaultLayerIndex = Mathf.RoundToInt(Mathf.Log(defaultLayer.value, 2));
        gameObject.layer = defaultLayerIndex;
    }

    private void HandleEnterCinematicState()
    {
        StateMachine.TransitionToCinematicState();
    }

    private void HandleExitCinematicState()
    {
        StateMachine.TransitionFromCinematicState();
    }
    #endregion

    #region PLATFORM TP MANAGEMENT
    public void OnPlatformMoving(Vector3 displacement) => _model.OnPlatformMoving(displacement);
    public void SetCanMove(bool canMove) => _canMove = canMove;

    /// <summary>
    /// Wired to the DialogueMovementBlockRelay. While a dialogue holds the player the UI map replaces
    /// the Player map, so no gameplay action fires and UI/Click passes the lines.
    /// </summary>
    public void SetDialogueCanMove(bool canMove)
    {
        SetCanMove(canMove);

        // InputHandler stops reporting movement while the Player map is off: without this the last
        // direction would survive and move the player if a respawn turns _canMove back on.
        _move = Vector2.zero;

        InputManager inputs = InputManager.Instance;
        if (inputs == null || !inputs.isActiveAndEnabled) return;

        inputs.UpdateActionMap(canMove ? ActionMaps.Player : ActionMaps.UI);
    }
    #endregion

    #region LASER MANAGEMENT
    // Any laser kills, whatever its glitch state.
    public void LaserReceived(GlitchState emitterState)
    {
        if (_isDead) return;
        View.SetAnimatorSpeed(0f);
        //_solvingController?.BurnShader();
        _respawnRoutine = StartCoroutine(RespawnPlayer(CauseOfDeath.Laser));
    }
    
    public void LaserNotReceived(GlitchState emitterState) { }
    #endregion

    #region CheckPoint y Respawn
    public void SetCheckPointPos(Vector3 newPos)
    {
        // No direction: the respawn keeps the camera's current yaw.
        SetCheckPoint(newPos, null, RoomCameraSwitcher.DefaultActivePriority, Vector3.zero);
    }

    // roomCamera: the camera of the room the checkpoint is in; on respawn it becomes the live one.
    // Null keeps whichever camera is live at death. viewDirection: where that camera looks on
    // respawn (horizontal only); zero keeps its current yaw.
    public void SetCheckPoint(Vector3 newPos, CinemachineCamera roomCamera, int roomCameraPriority, Vector3 viewDirection)
    {
        _checkPointPos = newPos;
        _checkPointCamera = roomCamera;
        _checkPointCameraPriority = roomCameraPriority;
        _checkPointViewDirection = viewDirection;
    }

    // Pans from the pose frozen at death to the checkpoint's room camera (cut to it, then the
    // fixed-duration respawn pan), or to the live camera when the checkpoint has none.
    private IEnumerator PanCameraToCheckpoint()
    {
        FollowController dying = ActiveFollow;
        if (dying == null) yield break;

        bool changesRoom = _cameraSwitcher != null && _checkPointCamera != null
                           && _checkPointCamera != _cameraSwitcher.ActiveCamera;
        if (!changesRoom)
        {
            // With room cameras the pan ends looking along the checkpoint's forward; single-camera
            // levels keep their orbit.
            if (_cameraSwitcher == null)
            {
                yield return dying.PanToTarget();
                yield break;
            }

            dying.GetFrozenPose(out var samePosition, out var sameOrientation);
            dying.AimAlong(_checkPointViewDirection);
            yield return dying.PanToTarget(samePosition, sameOrientation);
            yield break;
        }

        dying.GetFrozenPose(out var frozenPosition, out var frozenOrientation);
        _cameraSwitcher.ActivateWithCut(_checkPointCamera, _checkPointCameraPriority, _checkPointViewDirection);

        FollowController live = ActiveFollow;
        if (live == null) yield break;
        yield return live.PanToTarget(frozenPosition, frozenOrientation);
    }

    // A level load during the respawn cuts the sequence: no OnRespawned and no inputs back on
    // while the scene unloads. Camera and death effect are left as they are.
    private void CancelRespawn()
    {
        if (_respawnRoutine == null) return;

        StopCoroutine(_respawnRoutine);
        _respawnRoutine = null;
    }

    // The death effect hides the whole move: nothing is teleported until a fully covered frame was
    // rendered, and it only fades out once the player and the camera are in place.
    public IEnumerator RespawnPlayer(CauseOfDeath cause)
    {
        if (_isDead) yield break;

        _isDead = true;
        EndTeleportCamera();
        OnDied?.Invoke();
        OnDiedBy?.Invoke(cause);
        _interactableHandler.Clear();
        // Sin esto el set de solapados queda con entradas fantasma y cualquier interactuable que
        // siga dentro del radio al reaparecer no vuelve a entrar a la lista nunca.
        if (_interactionDetector != null) _interactionDetector.ResetTracking();
        if (_nearInteractionDetector != null) _nearInteractionDetector.ResetTracking();
        if (_teleportInteractionDetector != null) _teleportInteractionDetector.ResetTracking();

        if (cause == CauseOfDeath.Laser)
            View.DeathSound();
        else if (cause == CauseOfDeath.Fall)
        {
            View.FallSound();
            yield return new WaitForSeconds(1f);
            OnPlayerFell?.Invoke();
        }

        GlitchDeathController glitch = GlitchDeathController.Instance;
        if (glitch != null)
        {
            glitch.TriggerGlitch();
            while (glitch.isActiveAndEnabled && !glitch.IsFullyCovered) yield return null;
        }
        else
        {
            Debug.LogError($"[{nameof(PlayerController)}] No {nameof(GlitchDeathController)} in the scene; respawning uncovered.", this);
        }

        _model.SetRespawnPos(_checkPointPos);
        yield return WaitUntilReady(() => CC.isGrounded, "the player to land");
        // Still covered, so the pose frozen at death is never revealed at the checkpoint.
        View.SetAnimatorSpeed(1f);

        yield return PanCameraToCheckpoint();
        yield return WaitUntilReady(() => ActiveFollow == null || ActiveFollow.IsSettled, "the camera");

        if (glitch != null)
        {
            glitch.ReleaseHold();
            while (glitch.isActiveAndEnabled && glitch.IsPlaying) yield return null;
        }

        _respawnRoutine = null;
        _isDead = false;
        //_solvingController?.RespawnPlayer();
        _collider.enabled = true;
        OnRespawned?.Invoke();
    }

    // Always waits at least one frame. Gives up after MaxRespawnReadyWait so a checkpoint with no
    // floor can't leave the player locked behind the effect.
    private IEnumerator WaitUntilReady(Func<bool> isReady, string awaited)
    {
        float elapsed = 0f;
        do
        {
            yield return null;
            elapsed += Time.deltaTime;
        }
        while (!isReady() && elapsed < MaxRespawnReadyWait);

        if (!isReady())
            Debug.LogWarning($"[{nameof(PlayerController)}] The respawn gave up waiting for {awaited}.", this);
    }
    #endregion

    public void WalkSound()
    {
        if (!CC.isGrounded) return;

        View.WalkSound();
    }

    #region TRIGGERS MANAGEMENT
    private void OnTriggerEnter(Collider coll)
    {
        // El registro de interactuables lo maneja PlayerInteractionDetector (trigger fijo del jugador).
        if (coll.CompareTag("Void") && !_isDead)
            _respawnRoutine = StartCoroutine(RespawnPlayer(CauseOfDeath.Fall));
    }
    #endregion

    #region DEBUG GIZMOS
    // Dibuja una línea desde el jugador hasta cada interactuable registrado en la lista.
    // Verde = línea de visión despejada; rojo = bloqueada. Lee el flag CACHEADO que publica el
    // detector, no un raycast propio: así el gizmo muestra el mismo estado (debounce incluido)
    // que decide la selección, y no puede mentir respecto de lo que pasa en runtime.
    private void OnDrawGizmos()
    {
        if (!debug || _interactableHandler == null || _obstruction == null) return;

        Vector3 offset = Vector3.up * _obstruction.HeightOffset;
        Vector3 origin = transform.position + offset;

        foreach (var interactable in _interactableHandler.Interactables)
        {
            if (interactable == null) continue;

            Vector3 target = interactable.Transform.position + offset;

            Gizmos.color = _interactableHandler.HasLineOfSight(interactable) ? Color.green : Color.red;
            Gizmos.DrawLine(origin, target);
            Gizmos.DrawWireSphere(target, 0.15f);
        }
    }
    #endregion
}
public enum CauseOfDeath
{
    Teleport,
    Fall,
    Laser
}
