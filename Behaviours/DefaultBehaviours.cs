using System.Collections;
using Managers;
using Managers.Interfaces;
using UnityEngine;

namespace Behaviours
{
    /// <summary>
    /// The default damage behaviour for entities that take damage
    /// </summary>
    public class DefaultDamageBehaviour : IDamageable
    {
        /// <summary>
        /// Applies damage to the entity
        /// </summary>
        /// <param name="health">The health script of the entity</param>
        /// <param name="amount">The amount of damage to be applied</param>
        /// <param name="hitPosition"></param>
        public void Damage(Health health, float amount, Vector3 hitPosition)
        {
            health.CurrentHealth -= amount;
        }
    }

    /// <summary>
    /// The default death behaviour for entities that can die
    /// </summary>
    public class DefaultDeathBehaviour : IKillable
    {
        /// <summary>
        /// Deletes the entity from the scene
        /// </summary>
        /// <param name="health">The health script of the entity</param>
        public void Die(Health health)
        {
            Debug.LogError("Called default death behaviour");
            
            //If health has a death sound
            if (health.CanPlaySoundOnDeath)
            {
                //Plays the death sound
                AudioManager.Instance.PlaySoundByName(health.StrSoundToPlayOnDeath, 2, health.gameObject);
            }
            
            //Destroys the gameobject
            Object.Destroy(health.gameObject);
        }
    }

    /// <summary>
    /// The default regeneration behaviour for entities that can regenerate health
    /// </summary>
    public class DefaultRegenerationBehaviour : IRegeneratable
    {
        /// <summary>
        /// Regenerates health for the entity at set intervals while the entity is not at full health
        /// </summary>
        /// <param name="health">The health script of the entity</param>
        /// <returns>Nothing</returns>
        public IEnumerator Regenerate(Health health)
        {
            //Set the currently healing flag to true
            health.CurrentlyHealing = true;

			//While the current health is less than the maxhealth  
            while (health.CurrentHealth < health.MaxHealth)
            {
				//Wait for the health regeneration interval
                yield return new WaitForSeconds(health.HealthRegenerationInterval);

				//Regenerate the health by the set amount
                health.CurrentHealth += health.HealthRegenerationAmount;
            }
        
			//If the current health is greater than the max health
            if (health.CurrentHealth > health.MaxHealth)
            {
				//Set the current health to the max health
                health.CurrentHealth = health.MaxHealth;
            }
        
			//Set the currently healing flag to false
            health.CurrentlyHealing = false;
        }
    }

    /// <summary>
    /// The default heal behaviour for entities that can be healed
    /// </summary>
    public class DefaultHealBehaviour : IHealable
    {
        /// <summary>
        /// Heals the entity by a set amount
        /// </summary>
        /// <param name="health">The health script of the entity</param>
        /// <param name="amount">The amount that the entity will be healed by</param>
        public void Heal(Health health, float amount)
        {
			//Add the amount to the current health
            health.CurrentHealth += amount;
            
            //If the current health is greater than the max health
            if (health.CurrentHealth > health.MaxHealth)
            {
				//Set the current health to the max health
                health.CurrentHealth = health.MaxHealth;
            }
        }
    }

    /// <summary>
    /// The default immunity frame behaviour for entities that can have immunity frames
    /// </summary>
    public class DefaultImmunityFrameBehaviour : IImmunity
    {
        /// <summary>
        /// Provides immunity frames for the entity for a set duration when the entity takes damage
        /// </summary>
        /// <param name="health">The health script of the entity</param>
        /// <param name="duration">The duration of the immunity frames</param>
        /// <returns>Nothing</returns>
        public IEnumerator ImmunityFrames(Health health, float duration)
        {
			//Set the currently has immunity frames flag to true
            health.CurrentlyHasImmunityFrames = true;

			//Wait for the immunity frames duration
            yield return new WaitForSeconds(duration);

			//Set the currently has immunity frames flag to false
            health.CurrentlyHasImmunityFrames = false;
        }
    }
}