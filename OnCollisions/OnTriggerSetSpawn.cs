using SaveSystem.NewSaveScripts;
using UnityEngine;

/// <summary>
/// Set the spawn position of the player when colliding with the object
/// </summary>
public class OnTriggerSetSpawn : MonoBehaviour
{
    /// <summary>
    /// If colliding with the player, set the spawn position
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 6)
        {
            // Grab the scene spawn position updater component
            var sceneSpawnPositionUpdater = FindFirstObjectByType<SceneSpawnPositionUpdater>();
            //Debug.LogError(sceneSpawnPositionUpdater);
            
            // Update the spawn location
            sceneSpawnPositionUpdater.UpdateSpawnPosition(other.transform);
        }
    }
}
