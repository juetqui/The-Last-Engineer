using PrimeTween;
using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// "Hot/cold" feedback for a room where the player searches for an objective. Entering through the
/// entry trigger starts a continuous camera shake (overlapping Cinemachine impulses) and gamepad rumble
/// whose intensity goes from a serialized minimum to a maximum as the player gets closer to the
/// objective. The reference distance (minimum) is fixed: entry trigger position to objective.
/// The exit trigger, death and <see cref="StopFeedback"/> fade the effects out; respawning inside the
/// room bounds brings them back; pause cuts the rumble.
/// Once the <see cref="ReactorCleaningController"/> asks it to stop, the zone is completed and never
/// reactivates (until the scene reloads).
/// </summary>
[RequireComponent(typeof(CinemachineImpulseSource))]
public class ProximityFeedbackZone : MonoBehaviour
{
    private const float FadedIn = 1f;
    private const float FadedOut = 0f;
    // Squared distance under which a point counts as inside the room bounds (ClosestPoint returns the point itself).
    private const float InsideBoundsSqrEpsilon = 1e-6f;

    [Header("Objective")]
    [SerializeField] private Transform _target;

    [Header("Triggers")]
    [Tooltip("Starts the effects. Its position to the objective is the distance of minimum intensity.")]
    [SerializeField] private PlayerTriggerRelay _entryTrigger;
    [Tooltip("Fades the effects out (the player left the search room).")]
    [SerializeField] private PlayerTriggerRelay _exitTrigger;
    [Tooltip("Optional. When the player respawns inside this collider, the effects resume.")]
    [SerializeField] private Collider _roomBounds;

    [Header("Intensity")]
    [Tooltip("x = closeness (0 at the entry distance, 1 on the objective), y = intensity 0..1. Empty = linear.")]
    [SerializeField] private AnimationCurve _response = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    [Header("Camera shake (impulse)")]
    [SerializeField, Min(0f)] private float _minImpulseForce = 0.1f;
    [SerializeField, Min(0f)] private float _maxImpulseForce = 1f;
    [Tooltip("Seconds between impulses. Keep it below the impulse duration so they overlap into a continuous shake.")]
    [SerializeField, Min(0.01f)] private float _impulseInterval = 0.2f;

    [Header("Gamepad rumble (x = low frequency motor, y = high frequency motor, 0..1)")]
    [SerializeField] private Vector2 _minRumble = new Vector2(0.05f, 0.05f);
    [SerializeField] private Vector2 _maxRumble = new Vector2(0.6f, 0.6f);

    [Header("Fade")]
    [SerializeField, Min(0f)] private float _fadeInDuration = 0.5f;
    [SerializeField, Min(0f)] private float _fadeOutDuration = 1f;
    [SerializeField] private Ease _fadeEase = Ease.InOutSine;

    [Header("Pause")]
    [Tooltip("Optional. Rumble stops while the game is paused.")]
    [SerializeField] private PauseGameController _pauseController;

    [Header("Reactor")]
    [Tooltip("Optional. When this reactor's cleaning sequence asks the feedback to stop, the zone fades out and stays completed.")]
    [SerializeField] private ReactorCleaningController _reactorCleaning;

    private CinemachineImpulseSource _impulseSource;
    private PlayerController _player;
    private float _referenceDistance;
    private float _fade;
    private float _impulseTimer;
    private bool _active;
    private bool _paused;
    // Set when the reactor sequence stops the feedback: the section is done and never reactivates.
    private bool _completed;
    private Tween _fadeTween;

    private void Reset()
    {
        // Continuous shake: a rumble shape that reaches every listener regardless of distance.
        CinemachineImpulseSource source = GetComponent<CinemachineImpulseSource>();
        source.ImpulseDefinition.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Rumble;
        source.ImpulseDefinition.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform;
        source.ImpulseDefinition.ImpulseDuration = 0.5f;
    }

    private void Awake()
    {
        _impulseSource = GetComponent<CinemachineImpulseSource>();

        if (_impulseSource.ImpulseDefinition.ImpulseType != CinemachineImpulseDefinition.ImpulseTypes.Uniform)
            Debug.LogWarning($"[{nameof(ProximityFeedbackZone)}] '{name}': the impulse type is not Uniform; the shake weakens with the distance to this object instead of following the objective.", this);

        if (_target == null || _entryTrigger == null || _exitTrigger == null)
        {
            Debug.LogError($"[{nameof(ProximityFeedbackZone)}] '{name}': assign the objective and both triggers.", this);
            enabled = false;
            return;
        }

        _referenceDistance = Vector3.Distance(_entryTrigger.transform.position, _target.position);
    }

    private void OnEnable()
    {
        if (_entryTrigger == null || _exitTrigger == null) return;

        _entryTrigger.PlayerEntered += HandleEntered;
        _exitTrigger.PlayerEntered += HandleExited;
        if (_pauseController != null) _pauseController.PauseChanged += HandlePauseChanged;
        if (_reactorCleaning != null) _reactorCleaning.FeedbackStopRequested += HandleReactorStopRequested;
        if (_player != null) SubscribeToPlayer(_player);
    }

    private void OnDisable()
    {
        if (_entryTrigger != null) _entryTrigger.PlayerEntered -= HandleEntered;
        if (_exitTrigger != null) _exitTrigger.PlayerEntered -= HandleExited;
        if (_pauseController != null) _pauseController.PauseChanged -= HandlePauseChanged;
        if (_reactorCleaning != null) _reactorCleaning.FeedbackStopRequested -= HandleReactorStopRequested;
        if (_player != null) UnsubscribeFromPlayer(_player);

        _fadeTween.Stop();
        _active = false;
        _fade = FadedOut;
        StopRumble();
    }

    private void Update()
    {
        if (_paused || _fade <= FadedOut || _player == null) return;

        float distance = Vector3.Distance(_player.transform.position, _target.position);
        float intensity = ProximityIntensityRules.Evaluate(distance, _referenceDistance, _response);

        ApplyRumble(intensity);
        TickImpulse(intensity);
    }

    /// <summary>
    /// Fades the effects out and leaves the zone inactive until the player enters it again.
    /// </summary>
    public void StopFeedback()
    {
        Deactivate();
    }

    private void HandleEntered(PlayerController player)
    {
        TrackPlayer(player);
        Activate();
    }

    private void HandleExited(PlayerController player)
    {
        TrackPlayer(player);
        Deactivate();
    }

    // Stops the feedback and tells the reactor when the fade-out reaches 0 (right away if already off).
    // If the fade is cut short (zone disabled), the reactor's timeout takes over.
    private void HandleReactorStopRequested()
    {
        _completed = true;
        Deactivate();

        // After Deactivate a live tween can only be a fade-out.
        if (_fadeTween.isAlive)
            _fadeTween.OnComplete(this, zone => zone.ReportStopToReactor());
        else
            ReportStopToReactor();
    }

    private void ReportStopToReactor()
    {
        if (_reactorCleaning != null) _reactorCleaning.ReportFeedbackStopped();
    }

    private void HandleDied()
    {
        Deactivate();
    }

    private void HandleRespawned()
    {
        if (IsInsideRoom(_player.transform.position)) Activate();
    }

    private void HandlePauseChanged(bool paused)
    {
        _paused = paused;
        if (paused) StopRumble();
    }

    private void Activate()
    {
        if (_completed || _active) return;
        _active = true;
        _impulseTimer = 0f;
        FadeTo(FadedIn, _fadeInDuration);
    }

    private void Deactivate()
    {
        if (!_active) return;
        _active = false;
        FadeTo(FadedOut, _fadeOutDuration);
    }

    private void FadeTo(float target, float duration)
    {
        _fadeTween.Stop();
        if (duration <= 0f)
        {
            SetFade(this, target);
            return;
        }

        _fadeTween = Tween.Custom(this, _fade, target, duration, SetFade, _fadeEase);
    }

    private static void SetFade(ProximityFeedbackZone zone, float value)
    {
        zone._fade = value;
        if (value <= FadedOut) zone.StopRumble();
    }

    private void ApplyRumble(float intensity)
    {
        if (InputManager.Instance == null) return;

        // Re-applied every frame: other systems' pulses end with StopRumble and would cut this one.
        Vector2 rumble = Vector2.Lerp(_minRumble, _maxRumble, intensity) * _fade;
        InputManager.Instance.RumblePulse(rumble.x, rumble.y);
    }

    private void TickImpulse(float intensity)
    {
        _impulseTimer -= Time.deltaTime;
        if (_impulseTimer > 0f) return;

        _impulseTimer = _impulseInterval;
        float force = Mathf.Lerp(_minImpulseForce, _maxImpulseForce, intensity) * _fade;
        _impulseSource.GenerateImpulseWithForce(force);
    }

    private void StopRumble()
    {
        if (InputManager.Instance != null) InputManager.Instance.StopRumble();
    }

    private bool IsInsideRoom(Vector3 position)
    {
        if (_roomBounds == null) return false;
        return (_roomBounds.ClosestPoint(position) - position).sqrMagnitude < InsideBoundsSqrEpsilon;
    }

    private void TrackPlayer(PlayerController player)
    {
        if (player == _player) return;
        if (_player != null) UnsubscribeFromPlayer(_player);
        _player = player;
        SubscribeToPlayer(_player);
    }

    private void SubscribeToPlayer(PlayerController player)
    {
        player.OnDied += HandleDied;
        player.OnRespawned += HandleRespawned;
    }

    private void UnsubscribeFromPlayer(PlayerController player)
    {
        player.OnDied -= HandleDied;
        player.OnRespawned -= HandleRespawned;
    }

    private void OnValidate()
    {
        if (_maxImpulseForce < _minImpulseForce) _maxImpulseForce = _minImpulseForce;

        CinemachineImpulseSource source = GetComponent<CinemachineImpulseSource>();
        if (source != null && source.ImpulseDefinition.ImpulseDuration <= _impulseInterval)
            Debug.LogWarning($"[{nameof(ProximityFeedbackZone)}] '{name}': impulse duration should be longer than the impulse interval, or the shake pulses instead of staying continuous.", this);
    }
}
