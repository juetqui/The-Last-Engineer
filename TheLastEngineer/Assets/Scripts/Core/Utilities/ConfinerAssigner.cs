using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Room trigger: when the player enters, the room's camera becomes the live one, aimed along this
/// trigger's forward (blue axis, horizontal only), so each entrance authors its own view. The
/// previous room camera drops to priority 0 and the CinemachineBrain blends between them. If the
/// room's camera is already live nothing is re-aimed. Each room camera keeps its own
/// UnionConfiner3D, so this no longer swaps volumes.
/// </summary>
public class ConfinerAssigner : MonoBehaviour
{
    private const float GizmoArrowLength = 3f;
    private static readonly Color GizmoArrowColor = Color.cyan;

    [SerializeField] private RoomCameraSwitcher _switcher;
    [SerializeField] private CinemachineCamera _roomCamera;
    [SerializeField, Min(RoomCameraSwitcher.InactivePriority)] private int _activePriority = RoomCameraSwitcher.DefaultActivePriority;

    private void Awake()
    {
        if (_switcher == null || _roomCamera == null)
            Debug.LogError($"[{nameof(ConfinerAssigner)}] '{name}': assign the room camera switcher and this room's camera.", this);
    }

    private void OnValidate()
    {
        Vector3 forward = transform.forward;
        if (forward.x * forward.x + forward.z * forward.z < CameraYawRules.MinHorizontalSqr)
            Debug.LogWarning($"[{nameof(ConfinerAssigner)}] '{name}': its forward points straight up/down, so entering keeps the camera's current yaw. Rotate it around Y only.", this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_switcher == null || _roomCamera == null) return;
        if (!other.TryGetComponent(out PlayerController _)) return;
        _switcher.Activate(_roomCamera, _activePriority, transform.forward);
    }

    private void OnDrawGizmos()
    {
        DirectionGizmos.DrawHorizontalArrow(transform.position, transform.forward, GizmoArrowLength, GizmoArrowColor);
    }
}
