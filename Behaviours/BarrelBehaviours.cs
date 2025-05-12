using System;
using Managers;
using Managers.Interfaces;
using UnityEngine;

namespace Behaviours
{
    /// <summary>
    /// The damage behaviour implemented by the barrels
    /// </summary>
    public class BarrelDamageBehaviour : IDamageable
    {
        /// <summary>
        /// Event that triggers when the health of the barrel changes, it sends the game object as a parameter
        /// </summary>
        public static event Action<GameObject> OnHealthChanged;
        
        /// <summary>
        /// Event that triggers when the barrel dies, it sends the game object as a parameter
        /// </summary>
        public static event Action<GameObject> OnBarrelDeath;

        /// <summary>
        /// Handles the damage applied to the barrel
        /// </summary>
        /// <param name="health">The health script of the barrel</param>
        /// <param name="amount">The amount of damage to be applied</param>
        /// <param name="hitPosition"></param>
        public void Damage(Health health, float amount, Vector3 hitPosition)
        {
            health.CurrentHealth -= amount;
        
            if (health.CurrentHealth > 0)
            {
                OnHealthChanged?.Invoke(health.gameObject);
            }
            else
            {
                OnBarrelDeath?.Invoke(health.gameObject);
            }
        }
    }

    /// <summary>
    /// The death behaviour implemented by the barrels
    /// </summary>
    public class BarrelDeathBehaviour : IKillable
    {
        /// <summary>
        /// Handles the death of the barrels. Does nothing.
        /// </summary>
        /// <param name="health">The health script of the barrel</param>
        public void Die(Health health)
        {
            // Do absolutely nothing. Important. Do not remove.
        }
    }
}