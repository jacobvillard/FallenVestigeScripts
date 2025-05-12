using UnityEngine;

/// <summary>
/// Attached to the bullet prefab to handle bullet behavior
/// </summary>
public class Bullet : MonoBehaviour {
    
    /// <summary>
    /// Damage the bullet will deal
    /// </summary>
    public float damageAmount = 25f;
    
    /// <summary>
    /// Layer mask to determine what the bullet cant hit
    /// </summary>
    public int ownerLayer;

    /// <summary>
    /// Destroy the object after 60 seconds
    /// </summary>
    private void Start()
    {
        Destroy(gameObject, 60f);
    }

    /// <summary>
    /// On collision with another object, do layer checks and then apply damage
    /// </summary>
    /// <param name="collision">The object that has been collided with</param>
    private void OnCollisionEnter(Collision collision) {
        // Check if the object that was hit is on the owner's layer
        if (collision.gameObject.layer == ownerLayer || collision.gameObject.layer == 8) {
            // If the object is on the owner's layer, return
            return;
        }
        
        // Grab the health and apply damage
        var health = collision.gameObject.GetComponent<Health>();
        if (health != null)
        {
            health.Damage(damageAmount, collision.transform.position);
        }
    
        Debug.Log("Detected collision with " + collision.gameObject.name);
        
        // Destroy the bullet after impact
        Destroy(gameObject);
    }
}
