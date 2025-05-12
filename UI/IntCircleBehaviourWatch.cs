using System.Collections;
using Managers.SingletonManagers;
using UnityEngine;

namespace UI {
    /// <summary>
    /// Controls the behaviour of the int circle
    /// </summary>
    public class IntCircleBehaviourWatch : MonoBehaviour 
    {
        private Transform _player; // Reference to the player
        
        /// <summary>
        /// Calls the assign player coroutine
        /// </summary>
        private void Start() {
            // Get the components
            StartCoroutine(AssignPlayer());
        }

        /// <summary>
        /// Assigns the player object, if the player object is null, retry after 0.1f
        /// </summary>
        /// <returns></returns>
        private IEnumerator AssignPlayer()
        {
            yield return new WaitForEndOfFrame();
            if (GameManager.Instance != null)
            {
                _player = GameManager.Instance.player.transform;
            }
            else
            {
                Invoke(nameof(RetryAssignPlayer), 0.1f);
            }
        }

        /// <summary>
        /// Retries to assign the player object
        /// </summary>
        private void RetryAssignPlayer()
        {
            StartCoroutine(AssignPlayer());
        }

        /// <summary>
        /// Make the int circle face the player
        /// </summary>
        private void Update() {
            // If the player or the mesh renderer is null, return
            if (!_player) return;

            // Look at the player
            transform.LookAt(_player);
        }
    }
}
