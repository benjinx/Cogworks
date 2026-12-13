using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.XInput;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;

public class DeviceManager : MonoBehaviour
{
    public enum DeviceType
    {
        Gamepad,
        KeyboardMouse, // UNITY_EDITOR, UNITY_STANDALONE
        Xbox, // UNITY_XBOXONE, UNITY_GAMECORE_XBOX
        Playstation, // UNITY_PS4, UNITY_PS5
        Switch, // UNITY_SWITCH
        SteamDeck, // SteamUtils.IsSteamRunningOnSteamDeck()
    }
    
    public InputDevice LastUsedDevice { get;  private set; }

    public DeviceType CurrentDeviceType { get; private set; } = DeviceType.KeyboardMouse;
    
    public event Action<DeviceType> InputDeviceChanged;

    private const float StickDeadZone = 0.2f;
    private const float MouseDeadZone = 1.0f;
    
    private void Awake()
    {
        if (!SingletonManager.CreateSingleton(this))
        {
            return;
        }

        InputSystem.onEvent += OnInputEvent;
    }

    private void OnDisable()
    {
        InputSystem.onEvent -= OnInputEvent;
    }

    private void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
    {
        // We only want state events or delta state events
        if (!eventPtr.IsA<StateEvent>() &&
            !eventPtr.IsA<DeltaStateEvent>())
        {
            return;
        }
    
        // We only care about these devices
        if (!(device is Keyboard) &&
            !(device is Mouse) &&
            !(device is Gamepad))
        {
            return;
        }
    
        // Ignore repeated events from the same device
        if (LastUsedDevice == device)
        {
            return;
        }
        
        // Check for stick drift
        if (device is Gamepad gamepad)
        {
            if (IsStickDrift(gamepad))
            {
                return;
            }
        }
        
        // Check for mouse drift
        if (device is Mouse mouse)
        {
            if (IsMouseDrift(mouse))
            {
                return;
            }
        }
        
        LastUsedDevice = device;
        
        DeviceType newDeviceType = GetDeviceType(device);
        
        // Don't notify listeners if the device category hasn't changed
        if (CurrentDeviceType == newDeviceType)
        {
            return;
        }
        
        CurrentDeviceType = newDeviceType;
        
        InputDeviceChanged?.Invoke(CurrentDeviceType);
        
        Debug.LogError("Device Updated: " + CurrentDeviceType);
    }

    private bool IsStickDrift(Gamepad gamepad)
    {
        Vector2 leftStick = gamepad.leftStick.ReadValue();
        Vector2 rightStick = gamepad.rightStick.ReadValue();
        
        float leftTrigger = gamepad.leftTrigger.ReadValue();
        float rightTrigger = gamepad.rightTrigger.ReadValue();
        
        Vector2 dpad = gamepad.dpad.ReadValue();

        return leftStick.magnitude > StickDeadZone ||
               rightStick.magnitude > StickDeadZone ||
               leftTrigger > StickDeadZone ||
               rightTrigger > StickDeadZone ||
               dpad.magnitude > StickDeadZone;
    }

    private bool IsMouseDrift(Mouse mouse)
    {
        return mouse.delta.ReadValue().magnitude > MouseDeadZone;
    }
    
    private DeviceType GetDeviceType(InputDevice device)
    {
        if (device is Keyboard ||
            device is Mouse)
        {
            return DeviceType.KeyboardMouse;
        }

        if (device is XInputController)
        {
            return DeviceType.Xbox;
        }

        if (device is DualSenseGamepadHID ||
            device is DualShockGamepad)
        {
            return DeviceType.Playstation;
        }

        if (device is SwitchProControllerHID)
        {
            return DeviceType.Switch;
        }

        if (device is Gamepad)
        {
            return DeviceType.Gamepad;
        }

        if (device.description.manufacturer.Contains("Valve") ||
            device.description.product.Contains("Steam Deck"))
        {
            return DeviceType.SteamDeck;
        }

        // Default
        return DeviceType.KeyboardMouse;
    }
}
