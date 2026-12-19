using System.Collections.Generic;
using System;
using UnityEngine;

public class DoorsView : MonoBehaviour
{
    [SerializeField] public bool _isOpen = false;
    [SerializeField] private bool _isBroken = false;
    private Animator _animator = default;
    private ParticleSystem _particulas = default;
    private AudioSource _openDoor = default;

    [SerializeField] private List<Renderer> _doorLight;

    [ColorUsageAttribute(true, true)]
    private Color _doorOpen = Color.green;
    [ColorUsageAttribute(true, true)]
    private Color _doorClosed = Color.red;

    // Not serialized: a lock lasts only for the current run of the level (a reload resets it).
    private bool _isLockedClosed = false;

    public Action<bool> OnOpen;

    public bool IsLockedClosed => _isLockedClosed;

    // Current state, unlike _isOpen (the authored initial one). Listeners read it to sync in their
    // Start, since the door may have opened before it.
    public bool IsOpen { get; private set; }

    private void Start()
    {
        if (_isOpen)
        {
            _animator = GetComponent<Animator>();
            _openDoor = GetComponent<AudioSource>();
            OpenDoor(true);
        }
        if (_isBroken)
        {
            _animator = GetComponent<Animator>();

            _animator.SetBool("IsBroken", true);

        }
    }

    public void Initialize()
    {
        if (_doorLight != null)
            for (int i = 0; i < _doorLight.Count; i++)
                _doorLight[i].material.SetColor("_EmissiveColor", _doorClosed);

        _animator = GetComponent<Animator>();
        _openDoor = GetComponent<AudioSource>();
        _particulas = GetComponentInChildren<ParticleSystem>();
        
        if (_isBroken) _animator.SetBool("IsBroken", true);
    }
    
    // Every opener (DoorController, DoorInspectionController...) goes through here, so a locked door
    // ignores them all and later source updates can't reopen it.
    public void OpenDoor(bool isRunning)
    {
        if (_isBroken || _isLockedClosed)
            return;

        ApplyState(isRunning);
    }

    // Closes the door for good with the regular close animation (Open -> Close has no exit time,
    // and the Close clip enables the door's blocking collider on its first frame).
    // Not the "IsBroken" animator state: that one is a door authored as broken from the start.
    public void LockClosed()
    {
        if (_isBroken || _isLockedClosed)
            return;

        _isLockedClosed = true;

        if (_animator == null || !_animator.isActiveAndEnabled)
        {
            Debug.LogWarning($"{nameof(DoorsView)} on '{name}': locked while its Animator is not active; the close animation can't play.", this);
            return;
        }

        ApplyState(false);
    }

    private void ApplyState(bool isRunning)
    {
        IsOpen = isRunning;
        _animator.SetBool("DoorActivated", isRunning);
        OnOpen?.Invoke(isRunning);

        if (isRunning)
        {
            if (_doorLight != null)
                for (int i = 0; i < _doorLight.Count; i++)
                    _doorLight[i].material.SetColor("_EmissiveColor", _doorOpen);

            _particulas.Play();
            _openDoor.Play();
        }
        else
        {
            if (_particulas != null) _particulas.Stop();
            if (_doorLight != null)
                for (int i = 0; i < _doorLight.Count; i++)
                    _doorLight[i].material.SetColor("_EmissiveColor", _doorClosed);
        }
    }
}
