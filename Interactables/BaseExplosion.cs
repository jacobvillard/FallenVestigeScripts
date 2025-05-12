using Cinemachine;
using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Controls the base explosion behaviour.
/// </summary>
[RequireComponent(typeof(CinemachineImpulseSource))]
public class BaseExplosion : MonoBehaviour, IExplodable
{
    //Reference to the CinemachineImpulseSource component
    private CinemachineImpulseSource _impulseSource;

    /// <summary>
    /// Gets the CinemachineImpulseSource component attached to the object.
    /// </summary>
    protected void GrabCinemachineImpulseSource()
    {
        _impulseSource = GetComponent<CinemachineImpulseSource>();
    }
    
    /// <summary>
    /// Explodes the object and applies damage to all targets within the explosion radius.
    /// </summary>
    /// <param name="explosionRadius">Radius of explosion</param>
    /// <param name="explosionDamage">Damage from explosion</param>
    /// <param name="targetLayers">Target layers to apply damage to</param>
    /// <param name="layersToIgnore">Layers to ignore</param>
    public virtual void Explode(float explosionRadius, float explosionDamage, LayerMask targetLayers,
        LayerMask layersToIgnore)
    {
        // Apply impulse to the camera
        _impulseSource.GenerateImpulse();
        
        // Identify the target layers that we want to apply damage to
        var colliders = Physics.OverlapSphere(transform.position, explosionDamage, targetLayers);

        // For each collider in the target layers, check if it is within the explosion radius
        foreach (var hit in colliders)
        {
            // Raycast variables
            var directionToTarget = (hit.transform.position - transform.position).normalized;
            var ray = new Ray(transform.position, directionToTarget);

            // Raycast to check for obstacles between the barrel and the target
            if (Physics.Raycast(ray, out var raycastHit, explosionRadius, ~layersToIgnore))
            {
                // If the raycast hit the target,
                if (raycastHit.collider == hit)
                {
                    Debug.Log($"Raycast hit {raycastHit.collider.gameObject.name}");

                    // Calculate the distance to the target
                    var distanceToTarget = Vector3.Distance(transform.position, hit.transform.position);
                    
                    //var damage = barrelExplosionDamage * (1 - distanceToTarget / barrelExplosionRadius); // If we want damage to scale to 0% at the edge of the radius
                    
                    // Calculate the damage based on the distance to the target
                    float damage;
                    if (distanceToTarget <= explosionRadius / 2)
                    {
                        // Apply maximum damage when in the first half of the barrels explosion radius
                        damage = explosionDamage; 
                    }
                    else
                    {
                        // Apply damage based on distance from the barrel when in the second half of the barrels explosion radius from 100% to 50% damage
                        var falloff = 1 - (distanceToTarget - explosionRadius / 2) / (explosionRadius / 2);
                        damage = explosionDamage * (0.5f + falloff * 0.5f);
                    }

                    // Log which target we’re about to apply damage to
                    Debug.Log($"Direct hit on {raycastHit.collider.gameObject.name}, applying damage");

                    // Get the health component of the target
                    var entityHealth = raycastHit.collider.GetComponent<Health>();

                    // Ensure health is bigger than 0 to prevent infinite loop - <3 Memory Leak
                    if (entityHealth != null && entityHealth.CurrentHealth > 0)
                    {
                        entityHealth.Damage(damage, raycastHit.collider.transform.position);
                        Debug.Log("Damage applied to Player.");
                    }
                }
                // Line of sight is blocked by an object
                else
                {
                    Debug.Log($"Line of sight blocked: {raycastHit.collider.gameObject.name} between barrel and {hit.gameObject.name}");
                }
            }
        }
    }
}
