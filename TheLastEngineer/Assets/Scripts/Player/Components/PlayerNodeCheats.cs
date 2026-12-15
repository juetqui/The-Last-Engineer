using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Cheat codes that spawn a node at the player's drop point: Ctrl+Alt+D (Clean), Ctrl+Alt+I
/// (Intangible) and Ctrl+Alt+G (Glitched). Active in every build, release included, by design.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerController), typeof(PlayerNodeHandler))]
public class PlayerNodeCheats : MonoBehaviour
{
    private const Key CleanKey = Key.D;
    private const Key IntangibleKey = Key.I;
    private const Key GlitchedKey = Key.G;

    [SerializeField] private NodeController _nodePrefab;

    private PlayerController _player;
    private PlayerNodeHandler _nodeHandler;

    private void Awake()
    {
        _player = GetComponent<PlayerController>();
        _nodeHandler = GetComponent<PlayerNodeHandler>();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.ctrlKey.isPressed || !keyboard.altKey.isPressed) return;
        if (!TryGetRequestedState(keyboard, out var state) || !CanSpawn()) return;

        Spawn(state);
    }

    private static bool TryGetRequestedState(Keyboard keyboard, out GlitchState state)
    {
        state = GlitchState.Clean;

        if (keyboard[CleanKey].wasPressedThisFrame) return true;

        if (keyboard[IntangibleKey].wasPressedThisFrame)
        {
            state = GlitchState.Intangible;
            return true;
        }

        if (keyboard[GlitchedKey].wasPressedThisFrame)
        {
            state = GlitchState.Glitched;
            return true;
        }

        return false;
    }

    // The keys are read outside the Player action map, so every way of holding the player (death,
    // cinematic, dialogue, pause, Room Overview) has to be checked here.
    private bool CanSpawn()
    {
        if (_player.IsDead || !_player.CanMove) return false;
        if (_player.InputHandler != null && _player.InputHandler.IsGameplayBlocked) return false;

        var inputs = InputManager.Instance != null ? InputManager.Instance.playerInputs : null;
        return inputs != null && inputs.Player.enabled;
    }

    private void Spawn(GlitchState state)
    {
        if (_nodePrefab == null)
        {
            Debug.LogWarning("[PlayerNodeCheats] No node prefab assigned: can't spawn a node.", this);
            return;
        }

        var node = Instantiate(_nodePrefab, _nodeHandler.DropPosition, Quaternion.identity);

        // Awake already ran and Start has not: the node's views read this as their initial state.
        node.Glitch.SetState(state);
    }
}
