using UnityEngine;
using UnityEngine.Serialization;

// Flies the drone off-screen for the Room Overview: it climbs while the overview is being prepared
// (before the camera blend starts), stays up while the camera blends back, and comes down in view
// once the camera is back on the player (or the overview was cancelled). From the climb until it
// lands it blocks new overview entries, so the player can only toggle again with the drone back.
// At the top of the climb its renderers and lights turn off; they turn back on as the descent starts.
// The Animator (DronOverviewAnimator) is untouched.
[RequireComponent(typeof(DronController))]
public class DronOverviewFlight : MonoBehaviour
{
    private const float DefaultFlyHeight = 15f;
    private const float DefaultDescentDuration = 1.5f;

    [Tooltip("Height (m) the drone climbs above its hover so it leaves the frame before the camera moves.")]
    [SerializeField, Min(0f)] private float _flyHeight = DefaultFlyHeight;
    [Tooltip("Shape of the climb and of the descent (0..1 time to 0..1 height).")]
    [SerializeField] private AnimationCurve _flightCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [Tooltip("Seconds the drone takes to come back down once the camera is back on the player. The overview can't be entered again until it lands.")]
    [FormerlySerializedAs("_fallbackDescentDuration")]
    [SerializeField, Min(0f)] private float _descentDuration = DefaultDescentDuration;

    private DronController _drone;
    private RoomOverviewController _overview;

    private float _currentHeight;
    private float _fromHeight;
    private float _toHeight;
    private float _duration;
    private float _elapsed;
    private bool _isFlying;
    private bool _isBlockingEntry;

    private void Awake()
    {
        _drone = GetComponent<DronController>();
    }

    private void Start()
    {
        _overview = RoomOverviewController.Instance;
        if (_overview == null)
        {
            // Scene without Room Overview: nothing to react to.
            enabled = false;
            return;
        }

        _overview.StateChanged += HandleOverviewStateChanged;
    }

    private void OnDestroy()
    {
        SetEntryBlocked(false);
        if (_overview != null) _overview.StateChanged -= HandleOverviewStateChanged;
    }

    // The drone is deactivated on death and DronController resets its flight height on respawn.
    private void OnEnable()
    {
        _currentHeight = 0f;
        _toHeight = 0f;
        _isFlying = false;
        SetHidden(false);
    }

    // An inactive drone can't land: never leave the overview locked behind it, nor come back hidden.
    private void OnDisable()
    {
        SetEntryBlocked(false);
        SetHidden(false);
    }

    private void Update()
    {
        if (!_isFlying) return;

        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / _duration);
        float shaped = _flightCurve != null ? _flightCurve.Evaluate(t) : t;
        ApplyHeight(Mathf.LerpUnclamped(_fromHeight, _toHeight, shaped));

        if (t >= 1f) FinishFlight();
    }

    private void HandleOverviewStateChanged(RoomOverviewState state)
    {
        switch (state)
        {
            case RoomOverviewState.PreparingOverview:
                // Only an active drone can come back down to release the block.
                if (isActiveAndEnabled) SetEntryBlocked(true);
                FlyTo(_flyHeight, _overview.PreEnterDuration);
                break;
            case RoomOverviewState.Normal:
                // Camera back on the player (or overview cancelled): come down in view.
                if (_toHeight > 0f) FlyTo(0f, _descentDuration);
                break;
        }
    }

    private void FlyTo(float height, float duration)
    {
        _fromHeight = _currentHeight;
        _toHeight = height;
        _elapsed = 0f;
        _duration = duration;

        // Descending: visible from its first frame.
        if (height < _fromHeight) SetHidden(false);

        if (duration > 0f)
        {
            _isFlying = true;
            return;
        }

        ApplyHeight(height);
        FinishFlight();
    }

    private void FinishFlight()
    {
        _isFlying = false;
        if (_toHeight <= 0f) SetEntryBlocked(false);
        else SetHidden(true);
    }

    // Shared with the room presence (DronOverviewAnimator): the drone stays hidden while either asks.
    private void SetHidden(bool hidden)
    {
        if (_drone != null) _drone.SetHidden(this, hidden);
    }

    private void ApplyHeight(float height)
    {
        _currentHeight = height;
        _drone.SetFlightHeight(height);
    }

    private void SetEntryBlocked(bool blocked)
    {
        if (blocked == _isBlockingEntry || _overview == null) return;

        _isBlockingEntry = blocked;
        if (blocked) _overview.AddEntryBlocker(this);
        else _overview.RemoveEntryBlocker(this);
    }
}
