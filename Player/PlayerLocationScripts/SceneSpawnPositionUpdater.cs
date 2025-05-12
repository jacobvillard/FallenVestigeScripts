using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// Updates the spawn position of the player in the scene.
    /// </summary>
    public class SceneSpawnPositionUpdater : MonoBehaviour
    {
        /// <summary>
        /// The initial spawn location 
        /// </summary>
        public GameObject initialSpawnLocation;
        
        /// <summary>
        /// The secondary spawn location
        /// </summary>
        public GameObject secondarySpawnLocation;
        
        /// <summary>
        /// The spawn location to use
        /// </summary>
        public Vector3 spawnLocation;
        
        /// <summary>
        /// Sets the spawn location to the initial spawn location
        /// </summary>
        private void Start()
        {
            spawnLocation = initialSpawnLocation.transform.position;
        }
        
        /// <summary>
        /// Updates the spawn position to the given transform.
        /// </summary>
        /// <param name="spawnpointTransform">The spawnpoint transform</param>
        public void UpdateSpawnPosition(Transform spawnpointTransform)
        {
            spawnLocation = spawnpointTransform.position;
        }
    }
}