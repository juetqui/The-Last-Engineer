using System;
using UnityEngine;

/// <summary>
/// Forwards the player entering this trigger collider, so one owner can react to several trigger
/// volumes placed apart (e.g. a room's entry and exit).
/// </summary>
[RequireComponent(typeof(Collider))]
public class PlayerTriggerRelay : MonoBehaviour
{
    public event Action<PlayerController> PlayerEntered;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerController player))
            PlayerEntered?.Invoke(player);
    }
}
