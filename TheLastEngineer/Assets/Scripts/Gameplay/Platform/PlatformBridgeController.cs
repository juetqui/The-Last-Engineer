using UnityEngine;

/// <summary>
/// Lowers the bridge while its connection holds the correct node and raises it otherwise.
/// A single progress value chases the connection's current state, so the last change always wins and the
/// bridge can turn back from wherever it is. The Animator never plays on its own: it only poses the lower clip.
/// </summary>
public class PlatformBridgeController : MonoBehaviour
{
    private const float Raised = 0f;
    private const float Lowered = 1f;

    // State in AC_PlatformBridge. Posed by time instead of triggers: an unconsumed trigger stays latched
    // in the Animator and fires later, leaving the bridge opposite to its connection.
    private static readonly int LowerState = Animator.StringToHash("PlatformBridge_Set");

    [SerializeField] private Connection _connection;

    [Tooltip("Seconds a full raise or lower takes.")]
    [SerializeField, Min(0.01f)] private float _moveTime = 0.6666667f;

    private Animator _animator;
    private float _progress = Raised;
    private float _target = Raised;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _animator.speed = 0f;
    }

    // Runs before any Start, so the event Connection.Start raises for a pre-assigned node always arrives.
    private void OnEnable()
    {
        _connection.OnNodeConnected += OnNodeConnected;
        SyncTarget();
        ApplyPose();
    }

    private void OnDisable()
    {
        if (_connection != null) _connection.OnNodeConnected -= OnNodeConnected;
    }

    private void Update()
    {
        if (_progress == _target) return;

        _progress = Mathf.MoveTowards(_progress, _target, Time.deltaTime / _moveTime);
        ApplyPose();
    }

    private void OnNodeConnected(GlitchState _, bool __) => SyncTarget();

    private void SyncTarget() => _target = _connection.IsCorrectlyConnected ? Lowered : Raised;

    private void ApplyPose() => _animator.Play(LowerState, 0, _progress);
}
