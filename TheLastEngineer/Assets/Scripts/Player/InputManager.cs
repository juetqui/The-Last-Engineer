using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance = default;

    [SerializeField] private InputDeviceDetector _deviceDetector = default;
    public InputDeviceDetector DeviceDetector => _deviceDetector;

    [HideInInspector] public PlayerInput playerInput = default;
    [HideInInspector] public PlayerInputs playerInputs = default;
    
    #region PLAYER INPUTS
    [HideInInspector] public InputAction moveInput = default;
    [HideInInspector] public InputAction rotateInput = default;
    [HideInInspector] public InputAction interactInput = default;
    [HideInInspector] public InputAction setInput = default;
    [HideInInspector] public InputAction takeInput = default;
    [HideInInspector] public InputAction dashInput = default;
    [HideInInspector] public InputAction pauseInput = default;
    // Pause also lives in the PauseUI map: once paused the Player map is disabled, so this is what closes the menu.
    [HideInInspector] public InputAction pauseUIInput = default;
    // And in the UI map, which replaces the Player map during dialogues and the reactor cleaning sequence.
    [HideInInspector] public InputAction pauseFromUIMapInput = default;
    [HideInInspector] public InputAction resetCamInput = default;
    [HideInInspector] public InputAction cameraRight = default;
    [HideInInspector] public InputAction cameraLeft = default;
    [HideInInspector] public InputAction debugInput = default;
    [HideInInspector] public InputAction toggleRoomOverviewInput = default;
    #endregion

    #region UI INPUTS
    [HideInInspector] public InputAction rotate = default;
    [HideInInspector] public InputAction click = default;
    [HideInInspector] public InputAction rightClick = default;
    [HideInInspector] public InputAction resetRot = default;
    [HideInInspector] public InputAction cancelInput = default;
    #endregion

    // The device whose motors were last started; null while nothing vibrates.
    private Gamepad _rumblingGamepad = default;
    private Coroutine _rumbleRoutine = default;

    private ActionMaps _lastActionMap = default;
    private ActionMaps _currentActionMap = default;

    /// <summary>The requested map; while a scene loads it is applied once the load finishes.</summary>
    public ActionMaps CurrentActionMap => _currentActionMap;

    // While a scene loads every map is off; map changes requested meanwhile are applied when it finishes.
    private bool _isHeldByLoading = false;
    private LevelLoader _levelLoader = default;

    public Action OnInputsEnabled = delegate { };
    public Action OnInputsDisabled = delegate { };

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        playerInputs = new PlayerInputs();
        playerInput = GetComponent<PlayerInput>();
        _lastActionMap = ActionMaps.Player;
        _currentActionMap = ActionMaps.Player;

        if (_deviceDetector != null)
            _deviceDetector.Initialize();
    }

    private void OnDestroy()
    {
        // LevelLoader survives scene changes: a stale subscription would point to a destroyed manager.
        if (_levelLoader != null)
        {
            _levelLoader.LoadingStarted -= HoldInputs;
            _levelLoader.LoadingFinished -= ReleaseInputs;
        }

        // Motor speeds live on the device, not in the scene: without this a rumble running when the
        // scene unloads or Play Mode stops keeps going. Covers every device, including a rumble
        // started after OnDisable while the scene tears down.
        InputSystem.ResetHaptics();
    }

    public void OnEnable()
    {
        // The manager of a scene that is still fading in starts held.
        _isHeldByLoading = LevelLoader.Instance != null && LevelLoader.Instance.IsLoading;
        if (!_isHeldByLoading) playerInputs.Player.Enable();

        moveInput = playerInputs.Player.Move;
        rotateInput = playerInputs.Player.Rotate;
        dashInput = playerInputs.Player.Dash;
        interactInput = playerInputs.Player.Interact;
        setInput = playerInputs.Player.Set;
        takeInput = playerInputs.Player.Take;
        pauseInput = playerInputs.Player.Pause;
        pauseUIInput = playerInputs.PauseUI.Pause;
        pauseFromUIMapInput = playerInputs.UI.Pause;
        resetCamInput = playerInputs.Player.ResetCam;
        cameraRight = playerInputs.Player.CameraRight;
        cameraLeft = playerInputs.Player.CameraLeft;
        debugInput = playerInputs.Player.Debug;
        toggleRoomOverviewInput = playerInputs.Player.ToggleRoomOverview;

        rotate = playerInputs.UI.Rotate;
        click = playerInputs.UI.Click;
        rightClick = playerInputs.UI.RightClick;
        resetRot = playerInputs.UI.ResetRotation;
        cancelInput = playerInputs.UI.Cancel;

        if (!_isHeldByLoading) OnInputsEnabled?.Invoke();
    }

    public void OnDisable()
    {
        OnInputsDisabled?.Invoke();
        playerInputs.Player.Disable();
        // Disabling the object kills the coroutine that would end a pulse.
        StopRumble();
    }

    private void Start()
    {
        // Start and not OnEnable: in the first scene the loader's Awake may not have run by then.
        _levelLoader = LevelLoader.Instance;
        if (_levelLoader != null)
        {
            _levelLoader.LoadingStarted += HoldInputs;
            _levelLoader.LoadingFinished += ReleaseInputs;
        }

        if (!_isHeldByLoading) OnInputsEnabled?.Invoke();
    }

    private void HoldInputs()
    {
        if (_isHeldByLoading) return;

        _isHeldByLoading = true;
        playerInputs.Player.Disable();
        playerInputs.UI.Disable();
        playerInputs.PauseUI.Disable();
        OnInputsDisabled?.Invoke();
    }

    private void ReleaseInputs()
    {
        if (!_isHeldByLoading) return;

        _isHeldByLoading = false;
        if (!isActiveAndEnabled) return;

        UpdateActionMap(_currentActionMap);
        OnInputsEnabled?.Invoke();
    }

    public void UpdateToLastActionMap()
    {
        UpdateActionMap(_lastActionMap);
    }
    
    public void UpdateActionMap(ActionMaps newActionMap)
    {
        if (newActionMap != ActionMaps.PauseUI)
            _lastActionMap = newActionMap;

        _currentActionMap = newActionMap;
        if (_isHeldByLoading) return;

        playerInput.SwitchCurrentActionMap(newActionMap.ToString());

        if (newActionMap == ActionMaps.Player)
        {
            playerInputs.UI.Disable();
            playerInputs.PauseUI.Disable();
            playerInputs.Player.Enable();
        }
        else if (newActionMap == ActionMaps.UI)
        {
            playerInputs.Player.Disable();
            playerInputs.PauseUI.Disable();
            playerInputs.UI.Enable();
        }
        else
        {
            playerInputs.Player.Disable();
            playerInputs.UI.Disable();
            playerInputs.PauseUI.Enable();
        }
    }

    public void SetControlScheme(string scheme)
    {
        playerInputs.bindingMask = InputBinding.MaskByGroup(scheme);

        // Rumble is ignored outside the gamepad scheme, so nothing would refresh or fade a running one.
        if (scheme != GamepadCursor.GamepadScheme) StopRumble();
    }

    /// <summary>Vibrates for a fixed time, also while the game is paused. Replaces any running rumble.</summary>
    public void RumblePulse(float lowFrequency, float highFrequency, float duration)
    {
        if (!TrySetRumble(lowFrequency, highFrequency)) return;

        _rumbleRoutine = StartCoroutine(StopRumbleAfter(duration));
    }

    /// <summary>Vibrates until StopRumble: the caller owns the stop. Replaces any running rumble.</summary>
    public void RumblePulse(float lowFrequency, float highFrequency)
    {
        TrySetRumble(lowFrequency, highFrequency);
    }

    // Never depends on the control scheme or the current gamepad: either can change while the motors
    // run, and the device that was left vibrating is the one that must be silenced.
    public void StopRumble()
    {
        CancelRumbleTimer();

        if (_rumblingGamepad != null && _rumblingGamepad.added)
            _rumblingGamepad.SetMotorSpeeds(0f, 0f);

        _rumblingGamepad = null;
    }

    private bool TrySetRumble(float lowFrequency, float highFrequency)
    {
        Gamepad gamepad = Gamepad.current;
        if (gamepad == null || playerInput.currentControlScheme != GamepadCursor.GamepadScheme) return false;

        if (_rumblingGamepad != gamepad) StopRumble();
        else CancelRumbleTimer();

        _rumblingGamepad = gamepad;
        gamepad.SetMotorSpeeds(lowFrequency, highFrequency);
        return true;
    }

    private void CancelRumbleTimer()
    {
        if (_rumbleRoutine == null) return;

        StopCoroutine(_rumbleRoutine);
        _rumbleRoutine = null;
    }

    private IEnumerator StopRumbleAfter(float duration)
    {
        float currentTime = 0f;

        while (currentTime < duration)
        {
            // Unscaled: pausing mid-pulse must not keep the motors on for the whole pause.
            currentTime += Time.unscaledDeltaTime;
            yield return null;
        }

        _rumbleRoutine = null;
        StopRumble();
    }
}

public enum ActionMaps
{
    Player,
    UI,
    PauseUI
}
