using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Damage over an area of effect (use for molotov and similar objects)
/// </summary>
public class AoeDot : BaseDamageOverArea
{
    /// <summary>
    /// Damages the player inside the zone
    /// </summary>
    /// <param name="id">The Object instance ID</param>
    /// <param name="playerCharacterController">The CharacterController</param>
    /// <param name="playerScript">The Player script</param>
    protected override void PlayerStayLogic(int id, CharacterController playerCharacterController,  Player.Player playerScript)
    {
        PlayerDamageInZone(id, playerCharacterController, playerScript);
    }
    
    /// <summary>
    /// Damages the enemy inside the zone
    /// </summary>
    /// <param name="enemyNavMeshAgent">The enemy NavMeshAgent</param>
    /// <param name="id">The Object instance ID</param>
    /// <param name="other">The collider that is being collided with</param>
    protected override void EnemyStayLogic(NavMeshAgent enemyNavMeshAgent, int id, Collider other)
    {
        EnemyDamageInZone( id,  other);
    }
}
