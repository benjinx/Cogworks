using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonPlayerMovement : MonoBehaviour
{
    private CharacterController characterController;

    [Header("Input")]
    public InputAction move;
    public InputAction jumpMantle;
    public InputAction crouchSlide;
    public InputAction sprint;
    
    [Header("Standing")]
    public float moveSpeed = 5.0f;
    public float standingHeight = 2.0f;
    
    [Header("Crouch")]
    public float crouchSpeed = 2.5f;
    public float crouchingHeight = 1.0f;
    
    public LayerMask layerMask;
    
    private bool isCrouching = false;
    
    [Header("Sprint")]
    public float sprintSpeed = 7.5f;
    
    private bool isSprinting = false;

    [Header("Physics")]
    public float jumpHeight = 1.0f;
    
    private float gravity = -9.81f;
    private float verticalVelocity;
    
    private bool wantsToCrouch = false;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        
        move.Enable();
        jumpMantle.Enable();
        crouchSlide.Enable();
        sprint.Enable();
    }

    void Update()
    {
        UpdateCrouch();

        UpdateSprint();
        
        // Decide the correct speed
        float speed = isCrouching ? crouchSpeed : moveSpeed;
        
        speed = isSprinting ? sprintSpeed : moveSpeed;
        
        // Account for camera rotation
        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraRight = Camera.main.transform.right;
        
        cameraForward.y = 0;
        cameraRight.y = 0;
        
        cameraForward.Normalize();
        cameraRight.Normalize();
        
        Vector2 moveInput = move.ReadValue<Vector2>();

        
        Vector3 movementVector = cameraForward * moveInput.y +
                       cameraRight * moveInput.x;

        // Horizontal movement
        movementVector *= speed;

        // Grounded reset
        if (characterController.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2.0f;
        }
        
        // Jump
        if (jumpMantle.triggered &&
            characterController.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2.0f * gravity);
        }
        
        // Gravity
        verticalVelocity += gravity * Time.deltaTime;
        movementVector.y = verticalVelocity;
        
        // Move player
        characterController.Move(movementVector * Time.deltaTime);
        
        // Rotation
        characterController.transform.rotation = Quaternion.LookRotation(cameraForward, Vector3.up);
    }

    private void UpdateCrouch()
    {
        // Toggle crouch
        // if (playerInput.crouchInputAction.action.WasPressedThisFrame())
        // {
        //     wantsToCrouch = !wantsToCrouch;
        // }
        
        // Hold to crouch
        wantsToCrouch = crouchSlide.IsPressed();

        if (wantsToCrouch)
        {
            isCrouching = true;
        }
        else
        {
            float checkDistance = standingHeight - crouchingHeight;
            
            // Spherecast above us, if we're under an object, we can't uncrouch
            bool blockedAbove = Physics.CheckSphere(
                transform.position + Vector3.up * checkDistance,
                0.1f,
                layerMask);

            if (!blockedAbove)
            {
                isCrouching = false;
            }
        }
        
        // Height
        // so gravity is basically smoothly lowering us, and we then instantly stand up
        characterController.height = isCrouching ? crouchingHeight : standingHeight;
    }

    private void UpdateSprint()
    {
        // Toggle Sprint
        // if (playerInput.sprintInputAction.action.WasPressedThisFrame())
        // {
        //     isSprinting = !isSprinting;
        // }
        
        // Hold to sprint
        isSprinting = sprint.IsPressed();
    }
    
    private void OnDrawGizmos()
    {
        if (Camera.main == null) return;

        Gizmos.color = Color.green;

        float checkDistance = standingHeight - crouchingHeight;
        
        Vector3 position = transform.position;
        position.y += checkDistance;
        
        Gizmos.DrawLine(transform.position, position);
    }
}
