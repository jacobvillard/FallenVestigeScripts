using UnityEngine;

public class HamzasCamera : MonoBehaviour
{
    /// <summary>
    /// Speed of the camera movement
    /// </summary>
    public float moveSpeed = 10f;
    
    /// <summary>
    /// Mouse sensitivity for rotation
    /// </summary>
    public float sensitivity = 2f;
    
    /// <summary>
    /// Speed of camera rotation
    /// </summary>
    public float rotationSpeed = 3f;

    // TODO: [RenameVariables]    
    private float pitch = 0f;               // Rotation along the X axis (up/down)
    private float yaw = 0f;                 // Rotation along the Y axis (left/right)
    private bool isCursorLocked = false;    // Whether the cursor is locked or not

    /// <summary>
    /// Toggles the cursor lock state and visibility on key press of H, if it is locked moe and rotate the camera
    /// </summary>
    private void Update()
    {
        // Toggle cursor lock and visibility with 'H' key
        if (Input.GetKeyDown(KeyCode.H))
        {
            isCursorLocked = !isCursorLocked;
            ToggleCursor(isCursorLocked);
        }

        if (isCursorLocked)
        {
            // Mouse look for free-flight rotation
            yaw += sensitivity * Input.GetAxis("Mouse X");
            pitch -= sensitivity * Input.GetAxis("Mouse Y");
            pitch = Mathf.Clamp(pitch, -90f, 90f); // Limit vertical rotation

            // Apply the rotation
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

            // WASD movement
            var moveX = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
            var moveZ = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;
            float moveY = 0;

            if (Input.GetKey(KeyCode.Space)) moveY = moveSpeed * Time.deltaTime; // Move up (space)
            if (Input.GetKey(KeyCode.LeftControl)) moveY = -moveSpeed * Time.deltaTime; // Move down (ctrl)

            // Move the camera
            transform.Translate(moveX, moveY, moveZ);
        }
    }

    /// <summary>
    /// Toggles the cursor
    /// </summary>
    /// <param name="isLocked">Is the cursor locked</param>
    private void ToggleCursor(bool isLocked)
    {
        if (isLocked)
        {
            Cursor.lockState = CursorLockMode.Locked; // Lock the cursor to the center
            Cursor.visible = false; // Hide the cursor
        }
        else
        {
            Cursor.lockState = CursorLockMode.None; // Unlock the cursor
            Cursor.visible = true; // Show the cursor
        }
    }
}
