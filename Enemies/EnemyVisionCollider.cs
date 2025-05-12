using UnityEngine;

//Namespace for the enemies
namespace Enemies {
    /// <summary>
    /// Handles the enemy's vision collider
    /// </summary>
    public class EnemyVisionCollider : MonoBehaviour {
        
        //Reference to the enemy's state machine
        private EnemyStateMachine _enemyStateMachine;

        /// <summary>
        /// Gets the parent's BasicEnemy component
        /// </summary>
        private void Start() {
            //Get the enemy state machine
            _enemyStateMachine = GetComponentInParent<EnemyStateMachine>();
        }

        /// <summary>
        /// Checks if the player is in the enemy's vision collider
        /// </summary>
        /// <param name="other">Collider that has been collided with</param>
        private void OnTriggerEnter(Collider other) {
            // Check if the collided object is the player
            if (other.gameObject.layer == 6) {
                // Set the playerInColliderVision bool to true
                _enemyStateMachine.playerInColliderVision = true;
            }
        }

        /// <summary>
        /// Changes the playerInVision bool to false on exit if the player is no longer in the enemy's vision
        /// </summary>
        /// <param name="other">Collider that has been collided with</param>
        private void OnTriggerExit(Collider other) {
            // Check if the collided object is the player
            if (other.gameObject.layer == 6) {
                // Set the playerInColliderVision bool to false
                _enemyStateMachine.playerInColliderVision = false;
            }
        }
    }
}
