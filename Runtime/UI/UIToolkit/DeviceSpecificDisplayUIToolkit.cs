using System.Collections.Generic;
using UnityEngine;

public class DeviceSpecificDisplayUIToolkit : MonoBehaviour
{
    [System.Serializable]
    public class DisplayData
    {
        public DeviceManager.DeviceType deviceType;

        public InputIconSet objectsToDisplay = null;
    }
    
    public List<DisplayData> deviceSpecificData = new List<DisplayData>();
    
    private DeviceManager deviceManager;
    
    public void Start()
    {
        deviceManager = SingletonManager.Get<DeviceManager>();
        
        deviceManager.InputDeviceChanged += InputDeviceChanged;
        
        InputDeviceChanged(deviceManager.CurrentDeviceType);
    }

    private void OnDisable()
    {
        deviceManager.InputDeviceChanged -= InputDeviceChanged;
    }

    private void InputDeviceChanged(DeviceManager.DeviceType deviceType)
    {
        // Cache the group of objects to display based on the device type
        DisplayData dataToDisplay = 
            deviceSpecificData.Find(d => d.deviceType == deviceType);
        
        // Default
        if (dataToDisplay == null)
        {
            dataToDisplay = GetDefaultDisplay();
        }

        // If no default found, end
        if (dataToDisplay == null)
        {
            return;
        }
        
        // Change them all
        //SingletonManager.Get<HUDUI>().ChangeIconTexture(dataToDisplay.objectsToDisplay);
    }
    
    private DisplayData GetDefaultDisplay()
    {
        DeviceManager.DeviceType fallbackDeviceType = DeviceManager.DeviceType.KeyboardMouse;

#if UNITY_XBOXONE || UNITY_GAMECORE_XBOX
            fallbackDeviceType = DeviceManager.DeviceType.Xbox;
#endif

#if UNITY_PS4 || UNITY_PS5
            fallbackDeviceType = DeviceManager.DeviceType.Playstation;
#endif

#if UNITY_SWITCH
            fallbackDeviceType = DeviceManager.DeviceType.Switch;
#endif
        return deviceSpecificData.Find(d => d.deviceType == fallbackDeviceType);
    }
}
