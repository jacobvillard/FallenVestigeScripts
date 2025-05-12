using System;
using System.Collections.Generic;
using Enemies;
using Inventory;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Behaviours
{
    /// <summary>
    /// The death behaviour implemented by the enemies
    /// </summary>
    public class EnemyDeathBehaviour : IKillable
    {
        // An event that triggers when the enemy dies
        public static Action onEnemyDeath; 
        
        /// <summary>
        /// Handles the death of the enemies depending on their type
        /// </summary>
        /// <param name="health">The health script of the enemies</param>
        public void Die(Health health)
        {
            onEnemyDeath?.Invoke(); // Invoke the enemy death event
            var enemyStateMachine = health.GetComponent<EnemyStateMachine>(); // Grab the enemy state machine

            // Return if the enemy state machine is null
            if (enemyStateMachine == null)
            {
                return;
            }
            
            // Initialize the death sound
            var deathSound = "CrawlerDeath";
            
            // Set the death sound based on the enemy type
            switch (enemyStateMachine.enemyType)
            {
                case EnemyStateMachine.EnemyType.Crawler:
                    deathSound = "CrawlerDeath";
                    break;
                case EnemyStateMachine.EnemyType.Stalker:
                    deathSound = "StalkerDeath";
                    break;
                case EnemyStateMachine.EnemyType.Humza:
                    deathSound = "HumzaDeath";
                    break;
                default:
                    Debug.LogError("Enemy type not found");
                    break;
            }
            
            // Set the enemy to dead
            enemyStateMachine.IsDead = true; 

            // Play the death sound
            if (!string.IsNullOrEmpty(deathSound) && !GameManager.Instance.gameIsPaused)
            {
                AudioManager.Instance.PlayClipAtPoint(AudioManager.Instance.asset.GetAudioClipByName(deathSound), enemyStateMachine.transform.position);
            }
            
            
            // If the enemy type is a stalker
            if (enemyStateMachine.enemyType == EnemyStateMachine.EnemyType.Stalker)
            {
                // Remove the enemy from the list of enemies in the enemy manager
                EnemyManager.Instance.enemies.Remove(enemyStateMachine);
            }

            // Check if a camp needs to be destroyed for map updates
            if (health.transform.parent != null && health.transform.parent.TryGetComponent(out Camp camp))
            {
                // Check camp status
                camp.CheckCampStatus();
            }

            // Add XP to the player
            InventoryManager.Instance.AddXP(25);
        
            // Update the skill points text
            InventoryManager.Instance.UpdateSkillPointsText();
        
            // Destroy - This will change to being object pooled eventually
            Object.Destroy(health.gameObject);
        }
    }
    
    /// <summary>
    /// The damage behaviour implemented by the enemies
    /// </summary>
    public class EnemyDamageBehaviour : IDamageable
    {
        private EnemyStateMachine _enemyStateMachine; //Enemy state machine reference
        public static Action onEnemyDamage;           // An event that triggers when the enemy takes damage
        
        /// <summary>
        /// The damage behaviour for the player, which also applies the Tough As Nails modifier
        /// </summary>
        /// <param name="health">The health script of the player</param>
        /// <param name="amount">The amount of damage to be applied to the player</param>
        /// <param name="hitPosition">The hit position of the location of damage</param>
        public void Damage(Health health, float amount, Vector3 hitPosition)
        {
            onEnemyDamage?.Invoke(); // Invoke the enemy damage event
            health.CurrentHealth -= amount; // Apply damage to the health script
            _enemyStateMachine = health.GetComponent<EnemyStateMachine>(); // Grab the enemy state machine
            
            // Check if the enemy state machine is null
            if (_enemyStateMachine == null)
            {
                Debug.LogError("EnemyStateMachine not found on GameObject: " + health.gameObject.name);
                return;
            }
            
            // Play the damaged sound effect
            _enemyStateMachine.PlayDamagedSoundFx();
            
            // Create the visual effect at the hit position
            var vfx = Object.Instantiate(_enemyStateMachine.VisualPrefab, hitPosition, Quaternion.identity);
            
            //Destroy the visual effect after 0.5 seconds
            Object.Destroy(vfx, 0.5f);
        }
    }
}