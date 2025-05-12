using UnityEngine;

//Namespace for the enemies
namespace Enemies
{
    /// <summary>
    /// Despawns enemies that leave the play area
    /// </summary>
    public class EnemyDespawner : MonoBehaviour 
    {
        /// <summary>
        /// Kills the enemy when it leaves the play area
        /// </summary>
        /// <param name="other">Collider that is collided with</param>
        private void OnTriggerEnter(Collider other)
        {
            // Check if the collided object is an enemy
            if (other.gameObject.layer == 7)
            {
                // Destroy the enemy
                Destroy(other.gameObject);
            }
        }
    }
}
