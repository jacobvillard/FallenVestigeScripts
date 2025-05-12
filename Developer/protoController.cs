using UnityEngine;

/// <summary>
/// Testing controller for use in scenes
/// </summary>
public class protoController : MonoBehaviour
{
    //TODO: [RenameVariables]
    /// <summary>
    /// The speed of the controller
    /// </summary>
    public float speed = 5f;
    
    /// <summary>
    /// The camera sensitivity
    /// </summary>
    public float mouseSensitivity = 2f;
    
    /// <summary>
    /// The jump height of the controller
    /// </summary>
    public float jumpHeight = 1.5f;
    
    /// <summary>
    /// The gravity to be applied to the controller
    /// </summary>
    public float gravity = 9.81f;
    
    private Transform cameraTransform;
    private CharacterController controller;
    private Vector3 velocity;
    private float verticalLookRotation = 0f;
    private float horizontalLookRotation = 0f;

    /// <summary>
    /// Grabs the camera and character controller components and locks the cursor
    /// </summary>
    private void Start()
    {
        controller = GetComponent<CharacterController>();
        cameraTransform = GetComponentInChildren<Camera>().transform;
        Cursor.lockState = CursorLockMode.Locked;
    }

    /// <summary>
    /// Handles the movement and rotation of the player
    /// </summary>
    private void Update()
    {
        // Mouse Look
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Rotate player body (left/right)
        transform.Rotate(Vector3.up * mouseX);

        // Adjust vertical rotation (up/down) & Clamp it
        verticalLookRotation -= mouseY;
        verticalLookRotation = Mathf.Clamp(verticalLookRotation, -90f, 90f); // Prevent flipping

        // Apply rotation to camera ONLY on X-axis
        cameraTransform.localRotation  = Quaternion.Euler(verticalLookRotation, 0f, 0f);

        // Movement
        var moveX = Input.GetAxis("Horizontal");    
        var moveZ = Input.GetAxis("Vertical");

        var move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * speed * Time.deltaTime);

        // Jumping & Gravity
        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * 2f * gravity);
        }

        velocity.y -= gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
