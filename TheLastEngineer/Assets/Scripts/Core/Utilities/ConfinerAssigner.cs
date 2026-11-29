using Unity.Cinemachine;
using UnityEngine;

public class ConfinerAssigner : MonoBehaviour
{
    [SerializeField] private CinemachineConfiner3D _cameraConfiner;
    [SerializeField] private Collider _targetConfiner;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerController player) && _cameraConfiner.BoundingVolume != _targetConfiner)
            _cameraConfiner.BoundingVolume = _targetConfiner;
    }
}
