using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles duplicate config handlers in the scene
/// </summary>
public class ConfigHandler : MonoBehaviour
{
    /// <summary>
    /// Add the object to the DontDestroyOnLoad list
    /// </summary>
    private void Start()
    {
        DontDestroyOnLoad(this);
    }
        
    /// <summary>
    /// Subscribe to the scene loaded event
    /// </summary>
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    /// <summary>
    /// Unsubscribe from the scene loaded event
    /// </summary>
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    /// <summary>
    /// Unsubscribe from the scene loaded event
    /// </summary>
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>
    /// On scene loaded, check if the scene is not the main menu, if it is not, destroy the duplicate config handler
    /// </summary>
    /// <param name="scene">The current scene</param>
    /// <param name="mode">The mode used to load the scene</param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex != 0)
        {
            ConfigHandler[] configHandlers = FindObjectsOfType<ConfigHandler>(true);
            
            configHandlers[0].gameObject.SetActive(true);
            if (configHandlers.Length > 1)
            {
                Destroy(configHandlers[1].gameObject);
            }
        }
    }
}