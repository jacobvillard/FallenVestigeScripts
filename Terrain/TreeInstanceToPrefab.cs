using System;
using UnityEngine;

namespace Terrain {
    /// <summary>
    /// Class to replace TreeInstances on a terrain with prefabs
    /// </summary>
    public class TreeInstanceToPrefab : MonoBehaviour {
        /// <summary>
        /// Reference to the terrain component
        /// </summary>
        public UnityEngine.Terrain terrain;            
        private TreeInstance[] _originalTreeInstances;  // To store the original terrain tree data

        private void Start() {
            // Check if the terrain is assigned
            if (terrain == null) {
                Debug.LogError("Terrain not assigned.");
                return;
            }

            // Save the original tree data beforew modifying the terrain
            SaveOriginalTreeInstances();

            // Replace all terrain trees with prefabs
            ReplaceAllTreesWithPrefabs();
        }
        
        /// <summary>
        /// Saves the original tree instances
        /// </summary>
        private void SaveOriginalTreeInstances() {
            _originalTreeInstances = terrain.terrainData.treeInstances;
            //Debug.Log($"Saved {_originalTreeInstances.Length} original tree instances.");
        }

        /// <summary>
        /// Replaces all TreeInstances on the terrain with prefabs
        /// </summary>
        private void ReplaceAllTreesWithPrefabs() {
            var terrainData = terrain.terrainData;
            var trees = terrainData.treeInstances;
            var terrainPosition = terrain.transform.position;

            // Loop through all TreeInstances
            foreach (var tree in trees) {
                // Get the prefab associated with the tree prototype
                var prototype = terrainData.treePrototypes[tree.prototypeIndex];
                var treePrefab = prototype.prefab;

                // Skip if the tree prefab is null
                if (treePrefab == null){
                    Debug.LogWarning("Tree prototype prefab is null. Skipping.");
                    continue;
                }

                // Calculate the world position of the tree
                var worldPosition = Vector3.Scale(tree.position, terrainData.size) + terrainPosition;

                // Convert TreeInstance rotation to a Quaternion
                var rotation = Quaternion.Euler(0f, Mathf.Rad2Deg * tree.rotation, 0f);

                // Instantiate the tree prefab
                var spawnedTree = Instantiate(treePrefab, worldPosition, rotation);
                spawnedTree.transform.localScale = new Vector3(tree.widthScale, tree.heightScale, tree.widthScale);
                var rends = spawnedTree.GetComponentsInChildren<Renderer>();
                foreach (var rend in rends) {
                    rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                }
            }

            // Remove all TreeInstances from the terrain
            terrainData.treeInstances = Array.Empty<TreeInstance>();

            // Refresh the terrain to reflect the changes
            terrain.Flush();

            Debug.Log("All trees have been replaced with prefabs.");
        }
    
        /// <summary>
        /// When the application quits, restore the original tree instances
        /// </summary>
        private void OnApplicationQuit() {
            RestoreOriginalTrees();
        }

        /// <summary>
        /// When the GameObject is destroyed, restore the original tree instances
        /// </summary>
        private void OnDestroy() {
            RestoreOriginalTrees();
        }

        /// <summary>
        /// Restores the original tree instances
        /// </summary>
        private void RestoreOriginalTrees() {
            if (_originalTreeInstances == null || terrain == null)
            {
                Debug.LogWarning("No original tree data to restore.");
                return;
            }

            // Restore the original tree data
            terrain.terrainData.treeInstances = _originalTreeInstances;

            // Refresh the terrain to reflect the restored trees
            terrain.Flush();

            Debug.Log("Original terrain trees have been restored.");
        }
    }
}

