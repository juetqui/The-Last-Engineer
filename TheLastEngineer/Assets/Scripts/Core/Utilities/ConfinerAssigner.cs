using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Room trigger: when the player enters, the room's camera becomes the live one (the previous room
/// camera drops to priority 0 and the CinemachineBrain blends between them). Each room camera keeps
/// its own UnionConfiner3D, so this no longer swaps volumes.
/// </summary>
public class ConfinerAssigner : MonoBehaviour
{
    [SerializeField] private RoomCameraSwitcher _switcher;
    [SerializeField] private CinemachineCamera _roomCamera;
    [SerializeField, Min(RoomCameraSwitcher.InactivePriority)] private int _activePriority = RoomCameraSwitcher.DefaultActivePriority;

    private void Awake()
    {
        if (_switcher == null || _roomCamera == null)
            Debug.LogError($"[{nameof(ConfinerAssigner)}] '{name}': assign the room camera switcher and this room's camera.", this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_switcher == null || _roomCamera == null) return;
        if (!other.TryGetComponent(out PlayerController _)) return;
        _switcher.Activate(_roomCamera, _activePriority);
    }
}
