using UnityEngine;

/// <summary>
/// The only writer of the system cursor. Lives in the Loading Canvas, which survives scene changes, and
/// applies <see cref="CursorRules"/> every frame, so whatever else changes the cursor is corrected.
/// </summary>
public class CursorController : MonoBehaviour
{
    [SerializeField] private InputDeviceDetector _deviceDetector;

    private bool IsGamepadInUse => _deviceDetector != null && _deviceDetector.IsGamepadInUse;

    private void Awake()
    {
        if (_deviceDetector == null)
        {
            Debug.LogError($"{nameof(CursorController)}: no device detector assigned; the cursor won't hide for gamepads.", this);
            return;
        }

        // The main menu has no InputManager to start it.
        _deviceDetector.Initialize();
    }

    private void LateUpdate()
    {
        CursorDisplay display = ResolveDisplay();
        bool isVisible = display == CursorDisplay.Pointer;
        CursorLockMode lockMode = LockModeOf(display);

        if (Cursor.visible != isVisible) Cursor.visible = isVisible;
        if (Cursor.lockState != lockMode) Cursor.lockState = lockMode;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) return;

        // Written even if unchanged: the OS drops the lock on focus loss while Unity still reports it.
        CursorDisplay display = ResolveDisplay();
        Cursor.visible = display == CursorDisplay.Pointer;
        Cursor.lockState = LockModeOf(display);
    }

    private CursorDisplay ResolveDisplay()
    {
        GamepadCursor inspectionCursor = GamepadCursor.Instance;
        bool isLoading = LevelLoader.Instance != null && LevelLoader.Instance.IsLoading;
        bool hasCanvasCursor = inspectionCursor != null && inspectionCursor.CursorTransform != null;

        return CursorRules.Resolve(isLoading, CurrentContext(inspectionCursor), IsGamepadInUse, hasCanvasCursor);
    }

    private static CursorContext CurrentContext(GamepadCursor inspectionCursor)
    {
        // Every level has an InputManager (it is on the player); the main menu doesn't.
        InputManager inputs = InputManager.Instance;
        if (inputs == null) return CursorContext.MainMenu;

        if (inputs.CurrentActionMap == ActionMaps.PauseUI) return CursorContext.Paused;

        return inspectionCursor != null && inspectionCursor.IsInspecting ? CursorContext.Inspection : CursorContext.Gameplay;
    }

    private static CursorLockMode LockModeOf(CursorDisplay display) =>
        display == CursorDisplay.Centered ? CursorLockMode.Locked : CursorLockMode.None;
}
