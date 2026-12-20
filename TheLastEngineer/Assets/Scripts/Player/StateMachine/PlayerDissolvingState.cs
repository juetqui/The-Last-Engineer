using UnityEngine;

public class PlayerDissolvingState : IPlayerState
{
    private PlayerStateMachine _fsm = default;
    private PlayerController _player = default;

    private bool _isDissolving = false;
    private bool _isHoldingControls = false;
    private float _controlDelayLeft = 0f;

    private float _timer = 0f;
    private float _dissolveDuration = 0.25f;

    public PlayerDissolvingState(PlayerStateMachine fsm)
    {
        _fsm = fsm;
    }

    public void Enter(PlayerController player, PlayerNodeHandler nodeHanlder)
    {
        _player = player;
        _isDissolving = !_isDissolving;

        if (_isDissolving)
        {
            _timer = 0f;
            _player.SetCollisions(false);
            _player.PlayTeleportDissolveSound();
        }
        else
        {
            _timer = 1f;
            _player.PlayTeleportReintegrateSound();
        }

        _player.PlayTeleportPS();
    }

    public void Tick()
    {
        if (_isHoldingControls)
            WaitForControls();
        else if (_isDissolving)
            Dissolve();
        else
            Revert();
    }

    public void Exit()
    {
        // Here and not when the delay ends: a cinematic can take the player out of this state midway.
        ReleaseControls();
        _player = null;
    }

    public void HandleInteraction(IInteractable interactable) { }

    public void Cancel() { }

    private void Dissolve()
    {
        _timer += Time.deltaTime / _dissolveDuration;
        _player.Dissolving(_timer);

        if (_timer >= 1f)
            _fsm.TransitionToTeleport();
    }

    private void Revert()
    {
        _timer -= Time.deltaTime / _dissolveDuration;
        _player.Dissolving(_timer);

        if (_timer <= 0f)
        {
            // Blocked before SetCollisions turns the inputs back on. Gravity and layer do come back now,
            // so the player lands on the platform instead of floating through the delay.
            HoldControls();
            _player.SetCollisions(true);
            WaitForControls();
        }
    }

    private void HoldControls()
    {
        _isHoldingControls = true;
        _controlDelayLeft = _player.Data.TeleportControlDelay;
        _player.InputHandler.AddGameplayBlocker(this);
    }

    private void WaitForControls()
    {
        if (_controlDelayLeft <= 0f)
        {
            _fsm.TransitionToState(_fsm.LastState);
            return;
        }

        _controlDelayLeft -= Time.deltaTime;
    }

    private void ReleaseControls()
    {
        if (!_isHoldingControls) return;

        _isHoldingControls = false;
        _player.InputHandler.RemoveGameplayBlocker(this);
    }
}
