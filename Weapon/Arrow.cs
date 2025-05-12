using UnityEngine;

/// <summary>
/// Attached to the bullet prefab to handle bullet behavior [Obsolete]
/// </summary>
public class Arrow : MonoBehaviour {
    
    /// <summary>
    /// Damage the arrow will deal
    /// </summary>
    public float damageAmount;

    private Rigidbody _rigidbody;
    private SphereCollider _sphereCollider;
    
    /// <summary>
    /// Layer mask to determine what the bullet cant hit
    /// </summary>
    public int ownerLayer;
    
    /// <summary>
    /// Grab the rigidbody and sphere collider components
    /// </summary>
    private void Start() {
        _rigidbody = GetComponent<Rigidbody>();
        _sphereCollider = GetComponent<SphereCollider>();
    }
    
    /// <summary>
    /// On collision with another object, do layer checks and then apply damage
    /// </summary>
    /// <param name="collision">The object that has been collided with</param>
    private void OnCollisionEnter(Collision collision) {
        // Check if the object that was hit is on the owner's layer
        if (collision.gameObject.layer == ownerLayer || collision.gameObject.layer == gameObject.layer) {
            // If the object is on the owner's layer, return
            return;
        }

        // Grab the health and apply damage
        var health = collision.gameObject.GetComponent<Health>();
        health.Damage(damageAmount, Vector3.zero);
    
        //Turn off the rigidbody
        _rigidbody.isKinematic = true;
        _rigidbody.linearVelocity = Vector3.zero; 
        _rigidbody.angularVelocity = Vector3.zero;  
        _rigidbody.useGravity = false;  
        
        //Remove the sphere collider
        _sphereCollider.isTrigger = true;
        
        //Set the arrow as a child of the object it hit
        transform.SetParent(collision.transform);

        //Destroy the bullet after impact
        Destroy(gameObject, 60f);
    }
}
