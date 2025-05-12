using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Terrain {
    /// <summary>
    /// Culls the renderer of the water when it's not visible [Obsolete]
    /// </summary>
    public class CullWaterRenderer : MonoBehaviour {
    
        private WaterSurface _waterRenderer; // Assign the water renderer in the Inspector
    
        /// <summary>
        /// Gets the water renderer component on start
        /// </summary>
        private void Start() {
            _waterRenderer = GetComponent<WaterSurface>();
        }

        /// <summary>
        /// When the object becomes visible, enable the water renderer
        /// </summary>
        private void OnBecameVisible() {
            if (_waterRenderer != null) {
                _waterRenderer.enabled = true; // Enable the water renderer when visible
            }
        }

        /// <summary>
        /// When the object becomes invisible, disable the water renderer
        /// </summary>
        private void OnBecameInvisible() {
            if (_waterRenderer != null) {
                _waterRenderer.enabled = false; // Disable the water renderer when not visible
            }
        }
    }
}
