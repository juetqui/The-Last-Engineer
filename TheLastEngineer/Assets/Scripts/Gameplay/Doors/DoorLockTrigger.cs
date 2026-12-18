using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// When the player leaves this trigger, every Connection that powers the assigned doors releases its
// node and the node disappears (Connection.DiscardNode). The doors close and the tube lights drain
// through their regular source events; plugging another right node opens them again.
// Fires once per run of the level; reloading the scene makes it available again.
[RequireComponent(typeof(Collider))]
public class DoorLockTrigger : MonoBehaviour
{
    [Tooltip("Doors whose Connections drop their node (and so close) when the player leaves this trigger.")]
    [SerializeField] private List<DoorsView> _doors = new List<DoorsView>();

    [Header("Audio")]
    [Tooltip("Broken glass sound, played once when the nodes are released. Empty = no sound.")]
    [SerializeField] private AudioClip _breakClip;
    [SerializeField, Range(0f, 1f)] private float _volume = 1f;

    [Header("Events")]
    [Tooltip("Extra feedback when the nodes are released (particles, VFX, ambience...).")]
    [SerializeField] private UnityEvent _onDoorsLocked = new UnityEvent();

    // The player's root has more than one collider (capsule + CharacterController): only the last
    // one leaving counts, so they can't fire the trigger twice or early.
    private readonly HashSet<Collider> _playerColliders = new HashSet<Collider>();
    private readonly List<Connection> _connections = new List<Connection>();
    private bool _consumed;

    // Start, not Awake: DoorController caches its sources in its own Awake.
    private void Start()
    {
        CacheConnections();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_consumed || !IsPlayer(other)) return;
        _playerColliders.Add(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (_consumed || !_playerColliders.Remove(other)) return;

        // Player colliders disabled or destroyed inside the trigger never send their own exit.
        _playerColliders.RemoveWhere(IsStale);
        if (_playerColliders.Count > 0) return;

        ReleaseNodes();
    }

    private void ReleaseNodes()
    {
        _consumed = true;
        _playerColliders.Clear();

        foreach (var connection in _connections)
        {
            if (connection != null)
                connection.DiscardNode();
        }

        PlayBreakSound();
        _onDoorsLocked.Invoke();
    }

    // One sound per trigger, whatever the number of doors.
    private void PlayBreakSound()
    {
        if (_breakClip == null) return;

        if (SFXManager.Instance == null)
        {
            Debug.LogWarning($"{nameof(DoorLockTrigger)} on '{name}': no {nameof(SFXManager)} in the scene, break sound skipped.", this);
            return;
        }

        SFXManager.Instance.PlaySFX(_breakClip, transform, _volume);
    }

    // The Connections are found among the doors' own activation sources, once here, so the level
    // designer only assigns the doors. Other source types (LaserReceptor...) are left alone.
    private void CacheConnections()
    {
        foreach (var door in _doors)
        {
            if (door == null)
            {
                Debug.LogWarning($"{nameof(DoorLockTrigger)} on '{name}': a door slot is empty and will be skipped.", this);
                continue;
            }

            // Doors without a DoorController (e.g. opened by an inspection) have no sources.
            if (!door.TryGetComponent(out DoorController controller)) continue;

            foreach (var source in controller.ActivationSources)
            {
                if (source is Connection connection && connection != null && !_connections.Contains(connection))
                    _connections.Add(connection);
            }
        }
    }

    private static bool IsPlayer(Collider other) => other.TryGetComponent(out PlayerController _);

    private static bool IsStale(Collider collider) =>
        collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (TryGetComponent(out Collider trigger) && !trigger.isTrigger)
            Debug.LogWarning($"{nameof(DoorLockTrigger)} on '{name}': the Collider must have Is Trigger enabled.", this);
    }
#endif
}
