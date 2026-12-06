using System;
using UnityEngine;

public class PlayerObstacleTrigger : MonoBehaviour
{
    public Action<bool> OnPlayerEntered;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out PlayerController player))
        {
            OnPlayerEntered?.Invoke(true);
        }
    }
}
