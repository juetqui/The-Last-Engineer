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

    private Gamepad _gamepad = default;

    private ActionMaps _lastActionMap = default;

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

        if (_deviceDetector != null)
            _deviceDetector.Initialize();
    }

    private void OnDestroy()
    {
        if (_deviceDetector != null)
            _deviceDetector.Dispose();

        // Motor speeds live on the device, not in the scene: without this a rumble running when the
        // scene unloads or Play Mode stops keeps going. Unconditional, because StopRumble bails out
        // once PlayerInput has already lost its control scheme during teardown.
        InputSystem.ResetHaptics();
    }

    public void OnEnable()
    {
        playerInputs.Player.Enable();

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

        OnInputsEnabled?.Invoke();
    }

    public void OnDisable()
    {
        OnInputsDisabled?.Invoke();
        playerInputs.Player.Disable();
    }

    private void Start()
    {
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
    }

    private bool IsUsingGamepad()
    {
        _gamepad = Gamepad.current;
        
        bool hasGamepadScheme = playerInput.currentControlScheme == "Gamepad";
        bool hasGamepad = _gamepad != null;

        return hasGamepadScheme && hasGamepad;
    }

    public void RumblePulse(float lowFrequency, float highFrequency, float duration)
    {
        if (!IsUsingGamepad()) return;
            
        _gamepad.SetMotorSpeeds(lowFrequency, highFrequency);
        StartCoroutine(StopRumble(duration));
    }

    public void RumblePulse(float lowFrequency, float highFrequency)
    {
        if (!IsUsingGamepad()) return;
            
        _gamepad.SetMotorSpeeds(lowFrequency, highFrequency);
    }

    public void StopRumble()
    {
        if (!IsUsingGamepad()) return;

        _gamepad.SetMotorSpeeds(0f, 0f);
    }

    private IEnumerator StopRumble(float duration)
    {
        float currentTime = 0f;

        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            yield return null;
        }

        _gamepad.SetMotorSpeeds(0f, 0f);
    }
}

public enum ActionMaps
{
    Player,
    UI,
    PauseUI
}
