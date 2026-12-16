using UnityEngine;

// Drives the drone Animator's OnEagle bool: true while the player stands inside a room where the
// Room Overview is available, whatever the player is doing; false elsewhere or in scenes without
// a RoomOverviewController. Polled at an interval, not every frame: the room lookup walks the
// room volumes.
[RequireComponent(typeof(Animator))]
public class DronOverviewAnimator : MonoBehaviour
{
    private const float DefaultCheckInterval = 0.1f;
    private static readonly int OnEagleHash = Animator.StringToHash("OnEagle");

    [Tooltip("Seconds between checks of whether the player is in a room with the overview available.")]
    [SerializeField, Min(0f)] private float _checkInterval = DefaultCheckInterval;

    private Animator _animator;
    private bool _hasWritten;
    private bool _lastValue;
    private float _nextCheckTime;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    // The drone is deactivated on death and the Animator resets its parameters, so write again.
    private void OnEnable()
    {
        _hasWritten = false;
        _nextCheckTime = 0f;
    }

    private void Update()
    {
        if (Time.time < _nextCheckTime) return;
        _nextCheckTime = Time.time + _checkInterval;

        RoomOverviewController overview = RoomOverviewController.Instance;
        bool inOverviewRoom = overview != null && overview.IsPlayerInOverviewRoom;
        if (_hasWritten && inOverviewRoom == _lastValue) return;

        _animator.SetBool(OnEagleHash, inOverviewRoom);
        _lastValue = inOverviewRoom;
        _hasWritten = true;
    }
}
