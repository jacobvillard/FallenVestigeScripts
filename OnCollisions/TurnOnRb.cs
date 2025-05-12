using UnityEngine;

/// <summary>
/// Turns on the rigidbody when the player enters the collider
/// </summary>
public class TurnOnRb : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    
    /// <summary>
    /// On start, set the rigidbody to not use gravity
    /// </summary>
    private void Start()
    {
        rb.useGravity = false;
    }
    
    /// <summary>
    /// Handles the player entering the collider.
    /// </summary>
    /// <param name="other">The gameobject that is collided with</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player"))
        {
            rb.useGravity = true;
            Destroy(gameObject, 20);
        }
    }
}
