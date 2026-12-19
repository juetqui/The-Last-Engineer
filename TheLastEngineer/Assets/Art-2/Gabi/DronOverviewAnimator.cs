using UnityEngine;

// Reacts to whether the player stands inside a room where the Room Overview is available, whatever
// the player is doing (false elsewhere or in scenes without a RoomOverviewController):
// - Drives the drone Animator's OnEagle bool.
// - Drives the drone's presence: outside such a room the drone is tucked on the player's pivot, at
//   a small fraction of its scale, with its renderers and lights off. Entering one, it shows and
//   grows back to its original scale while moving out to its follow position; leaving, it shrinks
//   back onto the pivot and hides once fully shrunk.
// Polled at an interval, not every frame: the room lookup walks the room volumes.
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(DronController))]
public class DronOverviewAnimator : MonoBehaviour
{
    private const float DefaultCheckInterval = 0.1f;
    private const float DefaultGrowDuration = 0.5f;
    private const float DefaultShrinkDuration = 0.5f;
    private const float DefaultMinScale = 0.01f;
    private const float FullPresence = 1f;
    private const float FullScale = 1f;
    private static readonly int OnEagleHash = Animator.StringToHash("OnEagle");

    [Tooltip("Seconds between checks of whether the player is in a room with the overview available.")]
    [SerializeField, Min(0f)] private float _checkInterval = DefaultCheckInterval;
    [Tooltip("Seconds the drone takes to grow and move out of the player's pivot when entering a room with the overview.")]
    [SerializeField, Min(0f)] private float _growDuration = DefaultGrowDuration;
    [Tooltip("Seconds the drone takes to shrink back onto the player's pivot when leaving the room.")]
    [SerializeField, Min(0f)] private float _shrinkDuration = DefaultShrinkDuration;
    [Tooltip("Shape of the grow and of the shrink (0..1 time to 0..1 presence).")]
    [SerializeField] private AnimationCurve _presenceCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [Tooltip("Scale while tucked on the player's pivot, as a fraction of the drone's original scale.")]
    [SerializeField, Range(0f, 1f)] private float _minScale = DefaultMinScale;

    private Animator _animator;
    private DronController _drone;
    private bool _hasWritten;
    private bool _lastValue;
    private bool _inOverviewRoom;
    private float _nextCheckTime;
    // Linear progress 0..1; the curve shapes it before it reaches the drone.
    private float _presence;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _drone = GetComponent<DronController>();
    }

    // The drone is deactivated on death and the Animator resets its parameters, so write again.
    // It always comes back tucked on the pivot and grows from there if the player is in a room.
    private void OnEnable()
    {
        _hasWritten = false;
        _nextCheckTime = 0f;
        _inOverviewRoom = false;
        _presence = 0f;
        ApplyPresence();
        _drone.SetHidden(this, true);
    }

    // Disabled on its own: leave the drone as it was before this script drove it.
    private void OnDisable()
    {
        // Destroyed together with this one (scene unload): nothing to restore.
        if (_drone == null) return;

        _drone.SetHidden(this, false);
        _drone.SetPresence(FullPresence, FullScale);
    }

    private void Update()
    {
        if (Time.time >= _nextCheckTime)
        {
            _nextCheckTime = Time.time + _checkInterval;
            CheckRoom();
        }

        UpdatePresence();
    }

    private void CheckRoom()
    {
        RoomOverviewController overview = RoomOverviewController.Instance;
        _inOverviewRoom = overview != null && overview.IsPlayerInOverviewRoom;
        if (_hasWritten && _inOverviewRoom == _lastValue) return;

        _animator.SetBool(OnEagleHash, _inOverviewRoom);
        _lastValue = _inOverviewRoom;
        _hasWritten = true;
    }

    private void UpdatePresence()
    {
        if (_inOverviewRoom)
        {
            if (_presence >= FullPresence) return;

            // Visible from the first frame of the grow.
            if (_presence <= 0f) _drone.SetHidden(this, false);
            _presence = Step(_presence, FullPresence, _growDuration);
            ApplyPresence();
            return;
        }

        if (_presence <= 0f) return;

        _presence = Step(_presence, 0f, _shrinkDuration);
        ApplyPresence();
        if (_presence <= 0f) _drone.SetHidden(this, true);
    }

    private static float Step(float from, float to, float duration)
    {
        if (duration <= 0f) return to;
        return Mathf.MoveTowards(from, to, Time.deltaTime / duration);
    }

    private void ApplyPresence()
    {
        float shaped = _presenceCurve != null ? _presenceCurve.Evaluate(_presence) : _presence;
        _drone.SetPresence(shaped, Mathf.LerpUnclamped(_minScale, FullScale, shaped));
    }
}
