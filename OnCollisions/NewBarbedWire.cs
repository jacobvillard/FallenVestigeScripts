using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Handles the barbed wire damage and slow effect
/// </summary>
public class NewBarbedWire : BaseDamageOverArea
{
    /// <summary>
    /// Slows the player
    /// </summary>
    /// <param name="playerScript">The Player script</param>
    protected override void PlayerEntryLogic(Player.Player playerScript)
    {
        PLayerSlow( playerScript);
    }

    /// <summary>
    /// Damages the player
    /// </summary>
    /// <param name="id">Object instance ID</param>
    /// <param name="playerCharacterController">The CharacterController</param>
    /// <param name="playerScript">The Player script</param>
    protected override void PlayerStayLogic(int id, CharacterController playerCharacterController, Player.Player playerScript)
    {
        PlayerDamageOnMovement(id, playerCharacterController, playerScript);
    }
    
    /// <summary>
    /// Returns the play back to normal speed
    /// </summary>
    /// <param name="playerScript">The Player script</param>
    protected override void PlayerExitLogic( Player.Player playerScript)
    {
        PLayerNormalSpeed(playerScript);
    }
    
    /// <summary>
    /// Slows the enemy
    /// </summary>
    /// <param name="enemyNavMeshAgent">The enemy NavMeshAgent</param>
    /// <param name="id">Object instance ID</param>
    protected override void EnemyEntryLogic(NavMeshAgent enemyNavMeshAgent, int id)
    {
        EnemySlow(enemyNavMeshAgent, id);
    }
    
    /// <summary>
    /// Damages and slows the enemy
    /// </summary>
    /// <param name="enemyNavMeshAgent">The enemy NavMeshAgent</param>
    /// <param name="id">Object instance ID</param>
    /// <param name="other">The object that was collided with</param>
    protected override void EnemyStayLogic(NavMeshAgent enemyNavMeshAgent, int id, Collider other)
    {
        EnemyDamageOnMovement( enemyNavMeshAgent,  id,  other);
        EnemySlow(enemyNavMeshAgent, id);   
    }
    
    /// <summary>
    /// Returns the enemy back to normal speed
    /// </summary>
    /// <param name="enemyNavMeshAgent">The enemy NavMeshAgent</param>
    /// <param name="id">Object instance ID</param>
    protected override void EnemyExitLogic(NavMeshAgent enemyNavMeshAgent, int id)
    {
        if (cachedSpeed.TryGetValue(id, out float originalSpeed))
        {
            // Reset the enemy NavMeshAgent speed to its original value
            enemyNavMeshAgent.speed = originalSpeed;
        }
    }
}
