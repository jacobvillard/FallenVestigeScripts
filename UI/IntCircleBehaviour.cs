using System.Collections;
using Managers.SingletonManagers;
using UnityEngine;

namespace UI {
    /// <summary>
    /// Controls the behaviour of the int circle
    /// </summary>
    public class IntCircleBehaviour : MonoBehaviour {
        private Transform _player;          // Reference to the player
        private MeshRenderer _meshRenderer; // Reference to the mesh renderer

        // The radius within which the mesh is toggled
        [SerializeField] private float radius = 7.5f; 
        
        // Layer mask for objects that block the line of sight
        [SerializeField] private LayerMask obstacleMask;
        
        // Minimum distance to ignore for the raycast
        [SerializeField] private float minRaycastDistance = 0.5f;
        
        /// <summary>
        /// Assign the player and grab the mesh renderer
        /// </summary>
        private void Start() {
            // Get the components
            StartCoroutine(AssignPlayer());
            _meshRenderer = GetComponentInChildren<MeshRenderer>();
            _meshRenderer.receiveShadows = false;
        }

        /// <summary>
        /// Assign the player transform from the game manager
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
        /// If assigning the player transform failed, try again
        /// </summary>
        private void RetryAssignPlayer()
        {
            StartCoroutine(AssignPlayer());
        }

        /// <summary>
        /// If the int circle is within range of the player, enable the mesh renderer
        /// </summary>
        private void Update() {
            // If the player or the mesh renderer is null, return
            if (!_player || !_meshRenderer) return;
            
            // Check distance to the player
            var distanceToPlayer = Vector3.Distance(transform.position, _player.position);

            // Toggle mesh visibility based on distance
            _meshRenderer.enabled = distanceToPlayer <= radius;
            
            // Perform line-of-sight check
            var hasLineOfSight = !Physics.Linecast(_player.position, transform.position, obstacleMask);
            
            // Set the layer of the mesh renderer based on the line of sight
            _meshRenderer.gameObject.layer = hasLineOfSight ? LayerMask.NameToLayer($"fpsMask") : LayerMask.NameToLayer("Default");

            // Look at the player
            transform.LookAt(_player);
        }
    }
}