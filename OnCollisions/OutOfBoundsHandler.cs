using UnityEngine;

/// <summary>
/// Handles when the player gets out of bounds
/// </summary>
public class OutOfBoundsHandler : MonoBehaviour
{
    /// <summary>
    /// When the player hit the out of bounds area, kill the player
    /// </summary>
    /// <param name="other">The collider that is collided with</param>
    private void OnTriggerEnter(Collider other)
    {
        // Gran the health component
        var health = other.GetComponent<Health>();
        if (health != null)
        {
            // Kill the player
            health.Damage(1000000f, Vector3.zero);
            Debug.Log($"Entity was out of bounds and took damage at {Time.time}, {other.name}");
        }
    }
}
