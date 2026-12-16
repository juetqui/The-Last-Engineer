using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputDeviceDetector", menuName = "Systems/Input Device Detector")]
public class InputDeviceDetector : ScriptableObject
{
    public enum DeviceType
    {
        KeyboardMouse,
        Xbox,
        PlayStation,
        Switch,
        GenericGamepad,
        Unknown
    }

    public event Action<DeviceType> OnDeviceChanged;

    [SerializeField] private DeviceType _currentDevice = DeviceType.Unknown;
    public DeviceType CurrentDevice => _currentDevice;

    /// <summary>True while the last input came from a gamepad; one that is only plugged in doesn't count.</summary>
    public bool IsGamepadInUse { get; private set; }

    private bool _isInitialized;
    private InputAction _anyKeyAction;
    private InputAction _anyGamepadAction;

    public void Initialize()
    {
        if (_isInitialized) return;
        _isInitialized = true;

        // Resetear estado: un ScriptableObject retiene su valor entre sesiones de
        // Play en el editor, y DetectCurrentDevice() hace early-return si el device
        // no es Unknown. Sin este reset, la 2da sesion de Play nunca vuelve a detectar.
        _currentDevice = DeviceType.Unknown;
        IsGamepadInUse = false;

        // Crear acciones para detectar ANY input
        _anyKeyAction = new InputAction(
            name: "AnyKeyboardMouse",
            type: InputActionType.PassThrough
        );
        
        // Detectar CUALQUIER tecla, botón o movimiento del mouse
        _anyKeyAction.AddBinding("<Keyboard>/<Button>");
        _anyKeyAction.AddBinding("<Mouse>/<Button>");
        _anyKeyAction.AddBinding("<Mouse>/delta");

        _anyGamepadAction = new InputAction(
            name: "AnyGamepad",
            type: InputActionType.PassThrough
        );
        
        // Detectar CUALQUIER botón, dpad o stick del gamepad
        _anyGamepadAction.AddBinding("<Gamepad>/<Button>");
        _anyGamepadAction.AddBinding("<Gamepad>/dpad");
        _anyGamepadAction.AddBinding("<Gamepad>/leftStick");
        _anyGamepadAction.AddBinding("<Gamepad>/rightStick");

        // Callbacks cuando se detecta input
        _anyKeyAction.performed += ctx => OnKeyboardMouseInput(ctx);
        _anyGamepadAction.performed += ctx => OnGamepadInput(ctx);

        // Activar las acciones
        _anyKeyAction.Enable();
        _anyGamepadAction.Enable();

        // Eventos de conexión/desconexión
        InputSystem.onDeviceChange += OnDeviceChange;

        // It outlives scenes, so the device in use isn't forgotten on each load; also raised on leaving Play Mode.
        Application.quitting += Dispose;

        DetectCurrentDevice();
        
        // Debug.Log("InputDeviceDetector initialized");
    }

    public void Dispose()
    {
        if (!_isInitialized) return;
        _isInitialized = false;

        _anyKeyAction?.Disable();
        _anyKeyAction?.Dispose();
        
        _anyGamepadAction?.Disable();
        _anyGamepadAction?.Dispose();

        InputSystem.onDeviceChange -= OnDeviceChange;
        Application.quitting -= Dispose;

        // Limpiar suscriptores para evitar fugas / dobles callbacks entre sesiones
        // de Play en el editor (el SO y sus delegados sobreviven al stop de Play).
        OnDeviceChanged = null;

        // Debug.Log("InputDeviceDetector disposed");
    }

    private void OnKeyboardMouseInput(InputAction.CallbackContext context)
    {
        // El mouse virtual de GamepadCursor también es un Mouse: sus clicks (botón A) y su delta
        // (stick) no deben contar como uso de teclado/mouse.
        if (context.control.device.layout == "VirtualMouse") return;

        // Movimiento del mouse: exigir un desplazamiento mínimo (en pixeles) para
        // evitar que un micro-jitter del sensor cambie el dispositivo mientras se
        // está usando el gamepad. Las teclas/botones (magnitud 0-1) no se filtran.
        if (context.control.name == "delta")
        {
            const float MouseMoveThreshold = 2f;
            if (context.control.EvaluateMagnitude() < MouseMoveThreshold) return;
        }

        IsGamepadInUse = false;
        SetDevice(DeviceType.KeyboardMouse);
    }

    private void OnGamepadInput(InputAction.CallbackContext context)
    {
        // Ignorar drift del stick en reposo y micro-actuaciones: solo contar como
        // "uso del gamepad" un movimiento/press intencional. EvaluateMagnitude()
        // devuelve una magnitud normalizada tanto para sticks (Vector2) como botones.
        const float ActuationThreshold = 0.5f;
        if (context.control.EvaluateMagnitude() < ActuationThreshold) return;

        IsGamepadInUse = true;

        // Detectar qué tipo de gamepad generó el input usando el nombre del tipo
        var device = context.control.device;
        string deviceTypeName = device.GetType().Name;
        
        switch (deviceTypeName)
        {
            case "XInputController":
            case "XInputControllerWindows":
                SetDevice(DeviceType.Xbox);
                break;
            
            case "DualShockGamepad":
            case "DualShock4GamepadHID":
            case "DualSenseGamepadHID":
            case "DualShock3GamepadHID":
                SetDevice(DeviceType.PlayStation);
                break;
            
            default:
                // Para Switch y otros gamepads genéricos
                if (IsSwitchController(device))
                {
                    SetDevice(DeviceType.Switch);
                }
                else
                {
                    SetDevice(DeviceType.GenericGamepad);
                }
                break;
        }
    }

    private void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (change is InputDeviceChange.Added or InputDeviceChange.Removed or 
            InputDeviceChange.Reconnected or InputDeviceChange.Disconnected)
        {
            // Debug.Log($"Device {change}: {device.displayName}");
            DetectCurrentDevice();
        }
    }

    private void DetectCurrentDevice()
    {
        // Solo detectar en el inicio si no hay dispositivo detectado
        if (_currentDevice != DeviceType.Unknown) return;

        if (Gamepad.current != null)
        {
            var pad = Gamepad.current;
            string deviceTypeName = pad.GetType().Name;
            
            switch (deviceTypeName)
            {
                case "XInputController":
                case "XInputControllerWindows":
                    SetDevice(DeviceType.Xbox);
                    break;
                
                case "DualShockGamepad":
                case "DualShock4GamepadHID":
                case "DualSenseGamepadHID":
                case "DualShock3GamepadHID":
                    SetDevice(DeviceType.PlayStation);
                    break;
                
                default:
                    SetDevice(IsSwitchController(pad) ? DeviceType.Switch : DeviceType.GenericGamepad);
                    break;
            }
        }
        else if (Keyboard.current != null || Mouse.current != null)
        {
            SetDevice(DeviceType.KeyboardMouse);
        }
    }

    private bool IsSwitchController(InputDevice device)
    {
        // Detectar Switch Pro Controller por nombre ya que la clase específica no está disponible
        var deviceName = device.displayName.ToLower();
        return deviceName.Contains("switch") || 
               deviceName.Contains("pro controller") ||
               device.description.product.ToLower().Contains("switch");
    }

    public void ForceRefresh() => DetectCurrentDevice();

    private void SetDevice(DeviceType newDevice)
    {
        if (_currentDevice == newDevice) return;
        
        _currentDevice = newDevice;
        // Debug.Log($"{GetColor()}🎮 Input device changed to: {_currentDevice}</color>");
        OnDeviceChanged?.Invoke(_currentDevice);
    }

    private string GetColor()
    {
        return _currentDevice switch
        {
            DeviceType.KeyboardMouse => "<color=yellow>",
            DeviceType.Xbox => "<color=green>",
            DeviceType.PlayStation => "<color=blue>",
            DeviceType.Switch => "<color=red>",
            DeviceType.GenericGamepad => "<color=white>",
            _ => "<color=grey>"
        };
    }

    // Cleanup cuando el ScriptableObject se destruye
    private void OnDisable()
    {
        Dispose();
    }
}