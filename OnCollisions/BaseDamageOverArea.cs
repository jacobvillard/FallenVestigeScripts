using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

/// <summary>
/// A base class for damage over area effects.
/// </summary>
public class BaseDamageOverArea : MonoBehaviour
{
    // TODO: [RenameVariables]
    [FormerlySerializedAs("AreaDamage")] [FormerlySerializedAs("barbedWireDamage")] [SerializeField] protected float areaDamage;
    [SerializeField] protected float damageInterval = 1f;
    private Player.Player _player;
    private CharacterController _characterController;
    private readonly Dictionary<int, float> _lastDamageTime = new ();
    protected readonly Dictionary<int, float> cachedSpeed = new();

    #region EntryLogic
    
    /// <summary>
    /// Handles the entry logic for the barbed wire
    /// </summary>
    /// <param name="other">The entity that is entering the barbed wire</param>
    private void OnTriggerEnter(Collider other)
    {
        var id = other.gameObject.GetInstanceID();
        
        //Debug.LogError("Collision detected");
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            //Debug.LogError("Collision detected inside player");
            _player = other.gameObject.GetComponent<Player.Player>();
            Debug.Log(_player);
            PlayerEntryLogic( _player);
        }
        
        else
        {
            //Debug.LogError("Collision detected outside player");
        }

        _lastDamageTime.TryAdd(id, Time.time); // Initialise tracking
    }
    
    #endregion

    #region StayLogic
    
    /// <summary>
    /// Handles the logic for entities that are still within the barbed wire
    /// </summary>
    /// <param name="other">The entity that is still within the barbed wire</param>
    private void OnTriggerStay(Collider other)
    {
        var id = other.gameObject.GetInstanceID();
        
        //Debug.LogError("Collision detected");
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            _player ??= other.gameObject.GetComponent<Player.Player>();
            
            _characterController ??= _player.gameObject.GetComponent<CharacterController>();
            PlayerStayLogic(id, _characterController, _player);
        }
        
        else if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            var enemyNavMeshAgent = other.gameObject.GetComponent<NavMeshAgent>();
            if (enemyNavMeshAgent != null)
            {
                EnemyStayLogic(enemyNavMeshAgent,  id,  other);
            }
        }
        
        else
        {
            //Debug.LogError("Collision detected outside player");
        }
    }

    #endregion
    
    #region ExitLogic

    /// <summary>
    /// Handles the exit logic for the barbed wire
    /// </summary>
    /// <param name="other">The entity that is leaving the barbed wire</param>
    private void OnTriggerExit(Collider other)
    {
        var id = other.gameObject.GetInstanceID();
        
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            _player = other.gameObject.GetComponent<Player.Player>();
            PlayerExitLogic(_player);
        }
        
        else if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            var enemyNavMeshAgent = other.gameObject.GetComponent<NavMeshAgent>();
            if (enemyNavMeshAgent!=null)
            {
                EnemyExitLogic( enemyNavMeshAgent,  id);
            }
        }
        
        cachedSpeed.Remove(id); // Remove entity from tracking on exit
        _lastDamageTime.Remove(id); // Remove entity from tracking on exit
    }
    
    #endregion
    
    /// <summary>
    /// Check if we can apply damage to an entity
    /// </summary>
    /// <param name="id">The entity instance ID</param>
    /// <returns>If we can apply damage to the entity</returns>
    private bool CanApplyDamage(int id)
    {
        return !_lastDamageTime.ContainsKey(id) || Time.time - _lastDamageTime[id] >= damageInterval;
    }

    #region Logic calls
    /// <summary>
    /// Slows the Player down and prevents sprinting
    /// </summary>
    /// <param name="playerScript">The Player script</param>
    protected void PLayerSlow( Player.Player playerScript)
    {
        if (playerScript != null)
        {
            //Debug.LogError("the player is known");
            playerScript.IsSlowed = true;
        }
    }
    
    /// <summary>
    /// Re-enables the player's normal speed and sprinting
    /// </summary>
    /// <param name="playerScript">The Player script</param>
    protected void PLayerNormalSpeed(Player.Player playerScript)
    {
        if (_player != null)
        {
            // Reset the player's IsSlowed flag
            _player.IsSlowed = false;
        }
    }
    
    /// <summary>
    /// Resets the enemy speed to normal
    /// </summary>
    /// <param name="enemyNavMeshAgent">The enemy NavMeshAgent</param>
    /// <param name="id">The Object instance ID</param>
    protected void EnemyNormalSpeed(NavMeshAgent enemyNavMeshAgent, int id)
    {
        if (cachedSpeed.TryGetValue(id, out float originalSpeed))
        {
            // Reset the enemy NavMeshAgent speed to its original value
            enemyNavMeshAgent.speed = originalSpeed;
        }
    }
    
    /// <summary>
    /// Damages the player when they are moving inside the damage zone
    /// </summary>
    /// <param name="id">The Object instance ID</param>
    /// <param name="playerCharacterController">The CharacterController</param>
    /// <param name="playerScript">The Player script</param>
    protected void PlayerDamageOnMovement(int id, CharacterController playerCharacterController, Player.Player playerScript)
    {
        if (playerCharacterController != null)
        {
            Debug.LogError("Player detected");
            // Check the player's horizontal velocity (ignoring vertical movement)
            var velocity = playerCharacterController.velocity;
            var horizontalVelocityMagnitude = new Vector3(velocity.x, 0, velocity.z).magnitude;

            // Check if the player is moving and can take damage
            if (horizontalVelocityMagnitude > 0 && CanApplyDamage(id))
            {
                var health = playerScript.gameObject.GetComponent<Health>();
                health.Damage(areaDamage, Vector3.zero);
                //Debug.LogError("Player is moving and getting hurt a lot right now");
                _lastDamageTime[id] = Time.time; // Log the last time the entity took damage
            }
        }
    }
    
    /// <summary>
    /// Damages the enemy when they are moving inside the damage zone
    /// </summary>
    /// <param name="enemyNavMeshAgent">The enemy NavMeshAgent</param>
    /// <param name="id">The Object instance ID</param>
    /// <param name="other">The object that is being collided with</param>
    protected void EnemyDamageOnMovement(NavMeshAgent enemyNavMeshAgent, int id, Collider other)
    {
        var velocity = enemyNavMeshAgent.velocity;
        var horizontalVelocityMagnitude = new Vector3(velocity.x, 0, velocity.z).magnitude;
                
        // If the enemy is moving and can take damage
        if (horizontalVelocityMagnitude > 0 && CanApplyDamage(id))
        {
            var enemyHealth = other.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.Damage(areaDamage, other.transform.position);
                _lastDamageTime[id] = Time.time; // Log the last time the entity took damage
            }
        }
    }
    
    /// <summary>
    /// Slows the enemy down
    /// </summary>
    /// <param name="enemyNavMeshAgent">The enemy NavMeshAgent</param>
    /// <param name="id">The Object instance ID</param>
    protected void EnemySlow(NavMeshAgent enemyNavMeshAgent, int id)
    {
        var currentSpeed = enemyNavMeshAgent.speed;
        cachedSpeed.TryAdd(id, currentSpeed); 
        enemyNavMeshAgent.speed = 2;
    }
    
    /// <summary>
    /// Damages the player when they are inside the damage zone
    /// </summary>
    /// <param name="id">The Object instance ID</param>
    /// <param name="playerCharacterController">The CharacterController</param>
    /// <param name="playerScript">The Player script</param>
    protected void PlayerDamageInZone(int id, CharacterController playerCharacterController, Player.Player playerScript)
    {
        if (playerCharacterController != null)
        {
            // Check if the player can take damage
            if (CanApplyDamage(id))
            {
                var health = playerScript.gameObject.GetComponent<Health>();
           
                health.Damage(areaDamage, Vector3.zero);
                //Debug.LogError("Player is moving and getting hurt a lot right now");
                _lastDamageTime[id] = Time.time; // Log the last time the entity took damag
            }
        }
    }
    
    /// <summary>
    /// Damages the enemy when they are inside the damage zone
    /// </summary>
    /// <param name="id">The Object instance ID</param>
    /// <param name="other">The object that is being collided with</param>
    protected void EnemyDamageInZone(int id, Collider other)
    {
        if (CanApplyDamage(id))
        {
            var enemyHealth = other.GetComponent<Health>();
            if (enemyHealth != null)
            {
                enemyHealth.Damage(areaDamage, other.transform.position);
                _lastDamageTime[id] = Time.time; // Log the last time the entity took damage
            }
        }
    }
    
    /// <summary>
    /// Logic that runs when player enters the collider, to be overridden by derived class
    /// </summary>
    /// <param name="playerScript">The Player script</param>
    protected virtual void PlayerEntryLogic(Player.Player playerScript)
    {
        
    }
    
    /// <summary>
    /// Logic that runs when the player stays in the collider, to be overridden by derived class
    /// </summary>
    /// <param name="id">The Object instance ID</param>
    /// <param name="playerCharacterController">The CharacterController</param>
    /// <param name="playerScript">The Player script</param>
    protected virtual void PlayerStayLogic(int id, CharacterController playerCharacterController,  Player.Player playerScript)
    {
        
    }
    
    /// <summary>
    /// Logic that runs when player exits the collider, to be overridden by derived class
    /// </summary>
    /// <param name="playerScript">The Player script</param>
    protected virtual void PlayerExitLogic(Player.Player playerScript)
    {
        
    }
    
    /// <summary>
    /// Logic that runs when enemy enters the collider, to be overridden by derived class
    /// </summary>
    /// <param name="enemyNavMeshAgent">The enemy NavMeshAgent</param>
    /// <param name="id">The Object instance ID</param>
    protected virtual void EnemyEntryLogic(NavMeshAgent enemyNavMeshAgent, int id)
    {
        
    }
    
    /// <summary>
    /// Logic that runs when enemy stays in the collider, to be overridden by derived class
    /// </summary>
    /// <param name="enemyNavMeshAgent">The enemy NavMeshAgent</param>
    /// <param name="id">The Object instance ID</param>
    /// <param name="other"></param>
    protected virtual void EnemyStayLogic(NavMeshAgent enemyNavMeshAgent, int id, Collider other)
    {
        
    }
    
    /// <summary>
    /// Logic that runs when enemy exits the collider, to be overridden by derived class
    /// </summary>
    /// <param name="enemyNavMeshAgent">The enemy NavMeshAgent</param>
    /// <param name="id"></param>
    protected virtual void EnemyExitLogic(NavMeshAgent enemyNavMeshAgent, int id)
    {
        
      
    }
    
    #endregion
}
