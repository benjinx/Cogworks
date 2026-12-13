using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonPlayerCamera : MonoBehaviour
{
    public InputAction look;
    
    public bool invertY = false;
    
    [SerializeField]
    private float mouseSensitivity = 0.15f;
    
    [SerializeField]
    private float gamepadSensitivity = 200.0f;
    
    private CinemachinePanTilt cinemachinePanTilt;

    private void Start()
    {
        if (!Camera.main.TryGetComponent(out CinemachineBrain cinemachineBrain))
        {
            Camera.main.gameObject.AddComponent<CinemachineBrain>();
        }
        
        cinemachinePanTilt = GetComponent<CinemachinePanTilt>();
        
        look.Enable();
    }
    
    private void Update()
    {
        Vector2 lookVector = look.ReadValue<Vector2>();

        if (look.activeControl == null)
        {
            return;
        }

        float sensitivity = 0.0f;

        if (look.activeControl.device is Mouse)
        {
            sensitivity = mouseSensitivity;
        }
        else
        {
            sensitivity = gamepadSensitivity * Time.deltaTime;
        }

        ApplyToCinemachine(lookVector * sensitivity);
    }
    
    private void ApplyToCinemachine(Vector2 lookVector)
    {
        cinemachinePanTilt.PanAxis.Value += lookVector.x;

        float yDirection = invertY ? 1.0f : -1.0f;
        
        cinemachinePanTilt.TiltAxis.Value += lookVector.y * yDirection;
        
        // Limit up/down
        cinemachinePanTilt.TiltAxis.Value = Mathf.Clamp(cinemachinePanTilt.TiltAxis.Value, -70, 70);
    }
}
