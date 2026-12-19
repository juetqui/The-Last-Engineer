using System;
using UnityEngine;

public class PlayerObstacleTrigger : MonoBehaviour
{
    public Action<bool> OnPlayerEntered;
    public AudioSource audioSource;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerController>(out PlayerController player))
        {
            OnPlayerEntered?.Invoke(true);
            if (audioSource)
            {
                audioSource.Play();
            }

        }
    }
}
