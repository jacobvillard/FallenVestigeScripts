using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles duplicate player objects.
/// </summary>
public class PlayerHandler : MonoBehaviour
{
    /// <summary>
    /// Sets the player object to not be destroyed on load.
    /// </summary>
    private void Start()
    {
        DontDestroyOnLoad(this);
    }
        
    /// <summary>
    /// Subscribes to the scene loaded event.
    /// </summary>
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    /// <summary>
    /// Unsubscribes from the scene loaded event.
    /// </summary>
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    /// <summary>
    /// Unsubscribes from the scene loaded event.
    /// </summary>
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>
    /// If the scene is not the main menu, destroy duplicate player objects.
    /// </summary>
    /// <param name="scene">The current scene</param>
    /// <param name="mode">The method of scene loading</param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex != 0)
        {
            PlayerHandler[] playerHandlers = FindObjectsOfType<PlayerHandler>(true);
            
            // Putting this in a length of array check to avoid the error causes the correct one to be deleted sometimes, not sure how to solve
            playerHandlers[0].gameObject.SetActive(true);
            if (playerHandlers.Length > 1)
            {
                Destroy(playerHandlers[1].gameObject);
            }
        }
    }
}