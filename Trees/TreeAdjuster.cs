using UnityEngine;

namespace Trees {
    /// <summary>
    /// Adjusts tree positions
    /// </summary>
    public class TreeAdjuster : MonoBehaviour
    {
        /// <summary>
        /// Reference to the terrain
        /// </summary>
        public UnityEngine.Terrain terrain; 
        
        /// <summary>
        /// The amount to adjust the tree position by
        /// </summary>
        public float yOffset = -0.5f; 

        /// <summary>
        /// Adjusts the tree heights on start
        /// </summary>
        private void Start()
        {
            terrain = GetComponent<UnityEngine.Terrain>();
            //AdjustTreeShadows();
            AdjustTreeHeights();
        }

        /// <summary>
        /// Adjusts the height of the trees on the terrain
        /// </summary>
        private void AdjustTreeHeights()
        {
            if (terrain == null)
            {
                Debug.LogError("Terrain not assigned.");
                return;
            }
            
            var trees = terrain.terrainData.treeInstances;

            // Loop through all trees
            for (var i = 0; i < trees.Length; i++)
            {
                // Get the tree prefab using the prototype index
                var treePrototype = terrain.terrainData.treePrototypes[trees[i].prototypeIndex];
                var prefabName = treePrototype.prefab.name.ToLower();

                // Skip trees with "sapling" or "bush" in their name
                if (prefabName.Contains("sapling"))
                {
                    continue;
                }

                if (prefabName.Contains("bush"))
                {
                    continue;
                }

                // Adjust height for other trees
                var worldPosition = Vector3.Scale(trees[i].position, terrain.terrainData.size) + terrain.transform.position;
                var terrainHeight = terrain.SampleHeight(worldPosition);
                var newPosition = new Vector3(trees[i].position.x, terrainHeight / terrain.terrainData.size.y + yOffset,
                    trees[i].position.z);
                trees[i].position = newPosition;
                
            }

            // Update the terrain with the modified tree instances
            terrain.terrainData.treeInstances = trees;

            // Refresh the terrain to show changes
            terrain.Flush();
        }
        
        /// <summary>
        /// Disables shadows for all LODs above 0 on tree prefabs.
        /// </summary>
        private void AdjustTreeShadows()
        {
            if (terrain == null)
            {
                Debug.LogError("Terrain not assigned.");
                return;
            }

            var treePrototypes = terrain.terrainData.treePrototypes;

            // Loop through all tree prototypes
            foreach (var prototype in treePrototypes)
            {
                // Get the prefab associated with this tree prototype
                GameObject treePrefab = prototype.prefab;

                if (treePrefab == null)
                {
                    Debug.LogWarning("Tree prototype prefab is null. Skipping.");
                    continue;
                }

                // Check if the prefab has an LODGroup
                LODGroup lodGroup = treePrefab.GetComponent<LODGroup>();
                if (lodGroup == null)
                {
                    Debug.LogWarning($"Tree prefab {treePrefab.name} does not have an LODGroup. Skipping.");
                    continue;
                }

                // Get all LODs from the LODGroup
                var lods = lodGroup.GetLODs();

                // Disable shadows for all LODs above 0
                for (int i = 1; i < lods.Length; i++) // Start from LOD 1
                {
                    foreach (var renderer in lods[i].renderers)
                    {
                        if (renderer != null)
                        {
                            if (i == 0)
                            {
                                // Ensure shadows remain enabled for LOD 0
                                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                                Debug.Log($"Enabled shadows for renderer {renderer.name} in LOD {i} of {treePrefab.name}");
                            }
                            else
                            {
                                // Disable shadows for LOD 1 and above
                                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                                Debug.Log($"Disabled shadows for renderer {renderer.name} in LOD {i} of {treePrefab.name}");
                            }
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// Adds an OnCollisionPlaySound component to the bush prefab to play a sound on collision.
        /// </summary>
        /// <param name="Prefab">The bush prefab GameObject.</param>
        private void AddCollisionSound(GameObject Prefab)
        {
            if (Prefab.GetComponent<OnCollisionPlaySound>() == null)
            {
                Prefab.AddComponent<OnCollisionPlaySound>();
            }
        }
    }
}

