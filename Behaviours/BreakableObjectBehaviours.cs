using Managers;
using Managers.Interfaces;
using UnityEngine;

namespace Behaviours
{
    /// <summary>
    /// The death behaviour implemented by the breakable objects
    /// </summary>
    public class BreakableObjectDeathBehaviour : IKillable
    {
        /// <summary>
        /// Handles the death of the breakable objects
        /// </summary>
        /// <param name="health">The health script of the breakable objects</param>
        public void Die(Health health)
        {
            if (health.CurrentHealth <= 0)
            {
                var breakableObjectRigidBody = health.GetComponent<Rigidbody>();    // Grab the Rigidbody
                breakableObjectRigidBody.useGravity = true;                         // Enable gravity
                breakableObjectRigidBody.isKinematic = false;                       // Disable kinematic
                AudioManager.Instance.PlaySoundByName("WoodBreak", 1, null);  // Play the break sound
                Object.Destroy(health.gameObject, 120);                           // Destroy the object after 120 seconds
            }
        }
    }
}