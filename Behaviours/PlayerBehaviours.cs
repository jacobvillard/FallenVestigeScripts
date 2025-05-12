using System.Collections;
using Inventory;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using UI;
using UnityEngine;

namespace Behaviours
{
    /// <summary>
    /// The damage behaviour implemented by the player
    /// </summary>
    public class PlayerDamageBehaviour : IDamageable
    {
        private Player.Player _player;
        
        /// <summary>
        /// The damage resistance modifier for the player
        /// </summary>
        public float ToughAsNailsModifier
        {
            get => _toughAsNailsModifier;
            set => _toughAsNailsModifier = value;
        }

        // Tough As Nails modifier float
        private float _toughAsNailsModifier;

        /// <summary>
        /// The damage behaviour for the player, which also applies the Tough As Nails modifier
        /// </summary>
        /// <param name="health">The health script of the player</param>
        /// <param name="amount">The amount of damage to be applied to the player</param>
        /// <param name="hitPosition"></param>
        public void Damage(Health health, float amount, Vector3 hitPosition)
        {
            amount -= amount * _toughAsNailsModifier;                                               // Calculate the damage reduction
            health.CurrentHealth -= amount;                                                         // Apply the damage
            
            //AudioManager.Instance.PlayOneShot(AudioManager.Instance.sounds[4], health.gameObject);  // Play the damage sound
            AudioManager.Instance.PlaySoundByName("PlayerDamaged", 2, health.gameObject);
            GameManager.Instance.playerClass.Saturation();                                          // Apply the saturation effect
            
            var healthPercentage = health.CurrentHealth / health.MaxHealth;                     // Calculate the health percentage for the watch radial
            GameManager.Instance.RadialUpdate(0, healthPercentage);                             // Update the watch radial
        }
    }

    /// <summary>
    /// The death behaviour for the player
    /// </summary>
    public class PlayerDeathBehaviour : IKillable
    {
        /// <summary>
        /// Handles the player death
        /// </summary>
        /// <param name="health">The health script of the player</param>
        public void Die(Health health)
        {
            GameManager.Instance.playerIsDead = true;                                                           // Set the player to dead
            GameManager.Instance.playerClass.CanCrouch = false;                                                      // Disable crouching

            // Ensure that if the player somehow dies whilst the game end UI is up then it will disable itself
            GameManager.Instance.inGameEndUI = false;
            GameManager.Instance.GameEndUI.SetActive(false);
            
            // Ensure the watch is closed
            WatchSystem.Instance.CloseWatch();
            GameManager.Instance.inWatchUi = false;
            Time.timeScale = 0;                                                                                 // Pause the game
            
            health.CurrentHealth = 100;                                                                         // Reset the health
            GameManager.Instance.playerClass.IsSwimming = false;                                                // Ensure swimming flag is reset on death
            
            // Ensure the player has playeradjustments volume
            if (GameManager.Instance.playerClass.PlayerVolumeColorAdjustments != null)
            {
               
                GameManager.Instance.playerClass.PlayerVolumeColorAdjustments.saturation.Override(0f);        // Remove the saturation thing
            }
            
            // Enable the death screen
            GameManager.Instance.EnableDeathScreen();

            // Changes index of battery in completion manager
            CompletionManager.Instance.ResetBattery();
        }
    }

    /// <summary>
    /// The regeneration behaviour for the player 
    /// </summary>
    public class PlayerRegenerationBehaviour : IRegeneratable
    {
        /// <summary>
        /// Handles the regeneration of the player
        /// </summary>
        /// <param name="health">The health script of the player</param>
        /// <returns>Nothing</returns>
        public IEnumerator Regenerate(Health health)
        {
            // Set the currently healing flag to true
            health.CurrentlyHealing = true;
            
            // While the current health is less than the max health
            while (health.CurrentHealth < health.MaxHealth)
            {
                // Wait for the health regeneration interval
                yield return new WaitForSeconds(health.HealthRegenerationInterval);
                
                // Regenerate the health by the set amount
                health.CurrentHealth += health.HealthRegenerationAmount;
                
                // Ensure the saturation is updated everytime we update the player health
                GameManager.Instance.playerClass.Saturation();
                
                // Update the watch radial
                var healthPercentage = health.CurrentHealth / health.MaxHealth;
                GameManager.Instance.RadialUpdate(0, healthPercentage);
            }
            
            // Ensure that if the current health is greater than the max health
            if (health.CurrentHealth > health.MaxHealth)
            {
                // Set the current health to the max health
                health.CurrentHealth = health.MaxHealth;
            }
            
            // Reset the currently healing flag
            health.CurrentlyHealing = false;
        }
    }

    /// <summary>
    /// The heal behaviour for the player
    /// </summary>
    public class PlayerHealBehaviour : IHealable
    {
        /// <summary>
        /// Handles the healing of the player
        /// </summary>
        /// <param name="health">The health script of the player</param>
        /// <param name="amount">The amount of health to be applied</param>
        public void Heal(Health health, float amount)
        {
            // Add the amount to the current health
            health.CurrentHealth += amount;
            
            // Ensure the saturation is updated everytime we update the player health
            GameManager.Instance.playerClass.Saturation();
            
            // Update the watch radial
            var healthPercentage = health.CurrentHealth / health.MaxHealth;
            GameManager.Instance.RadialUpdate(0, healthPercentage);
        }
    }

    /// <summary>
    /// The immunity frame behaviour for the player
    /// </summary>
    public class PlayerImmunityFrameBehaviour : IImmunity
    {
        /// <summary>
        /// Handles the immunity frames for the player
        /// </summary>
        /// <param name="health">The health script of the player</param>
        /// <param name="duration">The duration of the immunity frames</param>
        /// <returns>Nothing</returns>
        public IEnumerator ImmunityFrames(Health health, float duration)
        {
            //Set the currently has immunity frames flag to true
            health.CurrentlyHasImmunityFrames = true;
            
            // Set the post processing effect to true
            GameManager.Instance.playerClass.SetDamagedPostProcessing(true);
            
            // Wait for the immunity frames duration
            yield return new WaitForSeconds(duration);
            
            // Remove the post processing effect
            GameManager.Instance.playerClass.SetDamagedPostProcessing(false);
            
            // Set the currently has immunity frames flag to false
            health.CurrentlyHasImmunityFrames = false;
        }
    }
}