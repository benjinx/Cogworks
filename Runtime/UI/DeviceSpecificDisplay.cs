using System.Collections.Generic;
using UnityEngine;

public class DeviceSpecificDisplay : MonoBehaviour
{
    [System.Serializable]
    public class DisplayData
    {
        public DeviceManager.DeviceType deviceType;

        public List<GameObject> objectsToDisplay = null;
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
        
        // Turn off all display data
        foreach (DisplayData displayData in deviceSpecificData)
        {
            foreach (GameObject gobj in displayData.objectsToDisplay)
            {
                if (gobj)
                {
                    gobj.SetActive(false);
                }
            }
        }

        // Verify we have a display
        if (dataToDisplay == null)
        {
            return;
        }
        
        // Turn on the current ones we should turn on
        foreach (GameObject gobj in dataToDisplay.objectsToDisplay)
        {
            if (gobj)
            {
                gobj.SetActive(true);
            }
        }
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
