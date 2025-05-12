using System.Collections;
using Managers.SingletonManagers;
using UnityEngine;

namespace Inventory.Items {
    
    /// <summary>
    /// A child of item component that will handle the pistols logic
    /// </summary>
    public class Railgun : ItemComponent 
    {
        [SerializeField] private Transform raySpawnPoint;
        [SerializeField] private float rayDistance = 1000f; 
        [SerializeField] private LineRenderer lineRenderer; 
        [SerializeField] private float beamDuration = 0.1f; 
        [SerializeField] private Material beamMaterial;
        [SerializeField] private Color beamColor = Color.cyan;

        /// <summary>
        /// Handle the line renderer
        /// </summary>
        private void Start() {
            if (lineRenderer == null) {
                Debug.LogWarning("Line Renderer not set on Railgun!");
                return;
            }
            
            //Set up Line Renderer
            lineRenderer.enabled = false;
            lineRenderer.positionCount = 2; 
            lineRenderer.material = beamMaterial;
            lineRenderer.startColor = beamColor;
            lineRenderer.endColor = beamColor;
        }

        /// <summary>
        /// Checks for input to use the railgun
        /// </summary>
        private void Update() {
            //Links key binds to their functions
            if (Input.GetKeyDown(InventoryManager.Instance.UseItem)) {
                Use();
            }
            else if (Input.GetKeyDown(InventoryManager.Instance.Ads)) {
                AimDownSight();
            }
        }
        
        /// <summary>
        /// Method to handle the aim down sight functionality
        /// </summary>
        private void AimDownSight() {
            // TODO: Implement Aim Down Sight functionality
        }

        /// <summary>
        /// Override the Use method to handle the railgun shooting
        /// </summary>
        public override void Use() {
            if (!CanUse()) {
                return;
            }
            
            Shoot();
        }

        /// <summary>
        /// Shoots the railgun
        /// </summary>
        private void Shoot() {
            // Cast a ray to see what the railgun hits
            var ray = GameManager.Instance.playerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;

            Vector3 endPosition;
            if (Physics.Raycast(ray, out hit, rayDistance)) {
                // Hit something
                endPosition = hit.point;
                
                // Apply damage if the object hit has a health component
                var health = hit.collider.gameObject.GetComponent<Health>();
                health.Damage(100, Vector3.zero);
                
                ImpactFX(hit.point, hit.normal);
            } else {
                // If no hit, set the beam to go to max range
                endPosition = ray.GetPoint(rayDistance);
            }

            // Draw the beam
            StartCoroutine(DrawBeam(raySpawnPoint.position, endPosition));
        }

        /// <summary>
        /// Draws the railgun beam for a short duration
        /// </summary>
        /// <param name="start">The start position</param>
        /// <param name="end">The end position</param>
        /// <returns>Enumerator that waits for the beamDuration before continuing</returns>
        private IEnumerator DrawBeam(Vector3 start, Vector3 end) {
            lineRenderer.SetPosition(0, start); 
            lineRenderer.SetPosition(1, end); 
            
            lineRenderer.enabled = true;
            
            yield return new WaitForSeconds(beamDuration);
            
            lineRenderer.enabled = false;
        }

        /// <summary>
        /// Creates an impact effect at the hit location (optional)
        /// </summary>
        /// <param name="position">The position of the impact</param>
        /// <param name="normal">The normal position</param>
        private void ImpactFX(Vector3 position, Vector3 normal) {
            //Create particle effects, sparks, or decals at the hit point
        }

        /// <summary>
        /// Disables the line renderer when the railgun is deactivated
        /// </summary>
        private void OnDisable() {
            //Ensure the Line Renderer is disabled when the railgun is deactivated
            lineRenderer.enabled = false;
        }
    }
}
