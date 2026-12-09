using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// Closes a set of doors for good when the player leaves this trigger: the node that powered them
// "breaks". It doesn't touch connections or nodes; each door ignores its sources from then on
// (DoorsView.LockClosed) and the tube lights of those sources drain (TubeLightController.PowerOff).
// Fires once per run of the level; reloading the scene makes it available again.
[RequireComponent(typeof(Collider))]
public class DoorLockTrigger : MonoBehaviour
{
    [Tooltip("Doors that close and stay closed when the player leaves this trigger.")]
    [SerializeField] private List<DoorsView> _doors = new List<DoorsView>();

    [Header("Audio")]
    [Tooltip("Broken glass sound, played once when the doors lock. Empty = no sound.")]
    [SerializeField] private AudioClip _breakClip;
    [SerializeField, Range(0f, 1f)] private float _volume = 1f;

    [Header("Events")]
    [Tooltip("Extra feedback when the doors lock (particles, VFX, ambience...).")]
    [SerializeField] private UnityEvent _onDoorsLocked = new UnityEvent();

    // The player's root has more than one collider (capsule + CharacterController): only the last
    // one leaving counts, so they can't fire the lock twice or early.
    private readonly HashSet<Collider> _playerColliders = new HashSet<Collider>();
    private readonly List<TubeLightController> _tubes = new List<TubeLightController>();
    private bool _consumed;

    // Start, not Awake: DoorController caches its sources in its own Awake.
    private void Start()
    {
        CacheTubes();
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

        LockDoors();
    }

    private void LockDoors()
    {
        _consumed = true;
        _playerColliders.Clear();

        foreach (var door in _doors)
        {
            if (door != null)
                door.LockClosed();
        }

        foreach (var tube in _tubes)
        {
            if (tube != null)
                tube.PowerOff();
        }

        PlayBreakSound();
        _onDoorsLocked.Invoke();
    }

    // One sound per lock, whatever the number of doors.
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

    // The tubes to drain are the ones driven by the doors' own activation sources (Connection,
    // LaserReceptor...), found once here so the level designer only assigns the doors.
    private void CacheTubes()
    {
        var found = new List<TubeLightController>();

        foreach (var door in _doors)
        {
            if (door == null)
            {
                Debug.LogWarning($"{nameof(DoorLockTrigger)} on '{name}': a door slot is empty and will be skipped.", this);
                continue;
            }

            // Doors without a DoorController (e.g. opened by an inspection) have no sources nor tubes.
            if (!door.TryGetComponent(out DoorController controller)) continue;

            foreach (var source in controller.ActivationSources)
            {
                if (!(source is Component component) || component == null) continue;

                component.GetComponents(found);
                foreach (var tube in found)
                {
                    if (!_tubes.Contains(tube))
                        _tubes.Add(tube);
                }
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
