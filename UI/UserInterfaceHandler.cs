using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles duplicate user interface objects.
/// </summary>
public class UserInterfaceHandler : MonoBehaviour
{
    /// <summary>
    /// Set the object to not be destroyed on load.
    /// </summary>
    private void Start()
    {
        DontDestroyOnLoad(this);
    }
        
    /// <summary>
    /// Subscrine to the scene loaded event.
    /// </summary>
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    /// <summary>
    /// Unsubscribe from the scene loaded event.
    /// </summary>
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    /// <summary>
    /// Unsubscribe 
    /// </summary>
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>
    /// If there is a duplicate user interface object, destroy it.
    /// </summary>
    /// <param name="scene">The current scene</param>
    /// <param name="mode">The method of scene loading</param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // When not on the main menu, destroy the duplicate user interface object
        if (scene.buildIndex != 0)
        {
            UserInterfaceHandler[] userInterfaceHandlers = FindObjectsOfType<UserInterfaceHandler>(true);
            
            userInterfaceHandlers[0].gameObject.SetActive(true);
            if (userInterfaceHandlers.Length > 1)
            {
                Destroy(userInterfaceHandlers[1].gameObject);
            }
        }
    }
}