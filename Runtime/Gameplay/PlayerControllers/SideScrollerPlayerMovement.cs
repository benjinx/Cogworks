using UnityEngine;
using UnityEngine.InputSystem;

public class SideScrollerPlayerMovement : MonoBehaviour
{
    public InputAction leftKey;
    public InputAction rightKey;

    public float movementSpeed = 5.0f;
    
    void Start()
    {
        leftKey.Enable();
        rightKey.Enable();
    }

    void Update()
    {
        if (leftKey.IsPressed())
        {
            transform.Translate(Vector3.left * (Time.deltaTime * movementSpeed));
        }
        else if (rightKey.IsPressed())
        {
            transform.Translate(Vector3.right * (Time.deltaTime * movementSpeed));
        }
    }
}
