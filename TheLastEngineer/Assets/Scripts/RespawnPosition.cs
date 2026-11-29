using Unity.Cinemachine;
using UnityEngine;

public class RespawnPosition : MonoBehaviour
{
    [Tooltip("Optional. Camera of the room this respawn point is in; it becomes the live camera when the player respawns here.")]
    [SerializeField] private CinemachineCamera _roomCamera;
    [SerializeField, Min(RoomCameraSwitcher.InactivePriority)] private int _roomCameraPriority = RoomCameraSwitcher.DefaultActivePriority;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerController> (out PlayerController playerController))
            playerController.SetCheckPoint(transform.position, _roomCamera, _roomCameraPriority, transform.forward);
    }
}
