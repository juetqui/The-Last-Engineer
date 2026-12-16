using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    public event Action<Vector2> OnMove = delegate { };
    public event Action OnDash = delegate { };
    public event Action OnInteractStart = delegate { };
    public event Action OnInteractCancel = delegate { };
    public event Action OnCancelSelect = delegate { };
    public event Action OnDebug = delegate { };

    // Set gives the node's state to the object, Take pulls it back. Tap only: they fire on press.
    public event Action OnSetStart = delegate { };
    public event Action OnTakeStart = delegate { };

    private InputManager _inputManager = default;

    // EnableInputs se llama desde Start, desde OnRespawned y desde SetCollisions(true), sin un
    // DisableInputs garantizado en el medio. Con interacciones idempotentes eso no se notaba;
    // con Set/Take una doble suscripción haría dos intercambios por pulsación.
    private bool _hooked = false;

    // Gameplay blockers by owner (Room Overview Mode). Separate from EnableInputs/DisableInputs and
    // PlayerController.SetCanMove on purpose: those are single shared flags that respawn, cinematics
    // and dialogue turn back on unconditionally, so a blocker added here is never lifted by another
    // system, and removing it never re-enables what another system blocked.
    private readonly HashSet<object> _gameplayBlockers = new HashSet<object>();

    public bool IsGameplayBlocked => _gameplayBlockers.Count > 0;

    /// <summary>
    /// Stops forwarding movement and gameplay actions (dash, interact, set, take, cancel, debug)
    /// until every owner that added a blocker removes it. Adding the same owner twice is a no-op.
    /// </summary>
    public void AddGameplayBlocker(object owner)
    {
        if (owner == null || !_gameplayBlockers.Add(owner) || _gameplayBlockers.Count != 1) return;

        // First blocker: stop the player now and close any hold in progress, whose canceled
        // callback is swallowed while blocked (same reason as DisableInputs).
        OnMove?.Invoke(Vector2.zero);
        OnInteractCancel?.Invoke();
    }

    public void RemoveGameplayBlocker(object owner)
    {
        if (owner == null) return;
        _gameplayBlockers.Remove(owner);
    }

    private void Start()
    {
        _inputManager = InputManager.Instance;
        if (_inputManager != null) _inputManager.OnInputsDisabled += StopMovement;
        EnableInputs();
    }

    private void OnDestroy()
    {
        if (_inputManager != null) _inputManager.OnInputsDisabled -= StopMovement;
    }

    // Update stops reporting movement while the Player map is off: without this the last direction
    // would keep moving the player.
    private void StopMovement() => OnMove?.Invoke(Vector2.zero);

    public void EnableInputs()
    {
        if (_inputManager == null || _hooked) return;

        _hooked = true;

        _inputManager.dashInput.performed += DashPerformed;
        _inputManager.interactInput.started += InteractStarted;
        _inputManager.interactInput.canceled += InteractCanceled;
        _inputManager.setInput.started += SetStarted;
        _inputManager.takeInput.started += TakeStarted;
        _inputManager.cancelInput.performed += CancelPerformed;
        _inputManager.debugInput.performed += DebugPerformed;
    }

    public void DisableInputs()
    {
        if (_inputManager == null || !_hooked) return;

        _hooked = false;

        _inputManager.dashInput.performed -= DashPerformed;
        _inputManager.interactInput.started -= InteractStarted;
        _inputManager.interactInput.canceled -= InteractCanceled;
        _inputManager.setInput.started -= SetStarted;
        _inputManager.takeInput.started -= TakeStarted;
        _inputManager.cancelInput.performed -= CancelPerformed;
        _inputManager.debugInput.performed -= DebugPerformed;

        // Al desenganchar en medio de una pulsación el canceled nunca llega, así que lo emitimos
        // nosotros: si no, un hold de Interact seguiría vivo con el jugador muerto o en pausa.
        OnInteractCancel?.Invoke();
    }

    private void OnDisable()
    {
        DisableInputs();
    }

    private void Update()
    {
        if (_inputManager == null || _inputManager.playerInputs == null || !_inputManager.playerInputs.Player.enabled) return;

        Vector2 moveVector = IsGameplayBlocked ? Vector2.zero : _inputManager.moveInput.ReadValue<Vector2>();
        OnMove?.Invoke(moveVector);
    }

    private void DashPerformed(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnDash?.Invoke(); }
    private void InteractStarted(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnInteractStart?.Invoke(); }
    private void InteractCanceled(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnInteractCancel?.Invoke(); }
    private void SetStarted(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnSetStart?.Invoke(); }
    private void TakeStarted(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnTakeStart?.Invoke(); }
    private void CancelPerformed(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnCancelSelect?.Invoke(); }
    private void DebugPerformed(InputAction.CallbackContext _) { if (!IsGameplayBlocked) OnDebug?.Invoke(); }
}
