using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles the lumen value of a light based upon the current scene
/// </summary>
public class LumenToggler : MonoBehaviour
{
    private Light _light;// The light component
    [SerializeField] private float defaultLumenValue = 40000; // The default lumen value
    [SerializeField] private float bunkerLumenValue = 8000; // The bunker lumen value

    /// <summary>
    /// Grab the light component and subscribe to the scene loaded event
    /// </summary>
    private void Awake()
    {
        _light = gameObject.GetComponentInChildren<Light>(); // Grab the light data
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    /// <summary>
    /// When the object with the script is enabled, disabled the reflector and change the lumen value
    /// </summary>
    private void OnEnable()
    {
        _light.enableSpotReflector = false;
        ChangeLumen();
    }

    /// <summary>
    /// When the object with the script is destroyed, unsubscribe from the scene loaded event
    /// </summary>
    private void OnDestroy()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    /// <summary>
    /// When the scene loads
    /// </summary>
    /// <param name="scene">The current scene</param>
    /// <param name="mode">The mode in which the scene was loaded - async etc</param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if(this == null)
            return;
        ChangeLumen();
    }

    /// <summary>
    /// Changes the Lumen value of the light based on the scene
    /// </summary>
    private void ChangeLumen()
    {
        // Return if the light component is null
        if (_light == null)
        {
            Debug.LogWarning($"LumenToggler on {this}, does not have a light component: {_light}", gameObject);
            return;
        }
        
        // Hard division value used as when reflector is disabled Unity auto changes intensity value set by script to what the
        // matching intensity value is with reflector off. i.e. 8000 with reflector on is 8000 * 12.566375f with reflector off
        
        //Get the current scene index
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        
        // If the current scene is a bunker scene
        if (currentSceneIndex == 6 || currentSceneIndex == 7 || currentSceneIndex == 4)
        {
            _light.enableSpotReflector = false;
            
            // Set the light intensity to the bunker lumen value divided by the hard division value
            _light.intensity = bunkerLumenValue / 12.566375f;
        }
        // If the current scene is not a bunker scene
        else
        {
            _light.enableSpotReflector = false;
            
            // Set the light intensity to the default lumen value divided by the hard division value
            _light.intensity = defaultLumenValue / 12.566375f;
        }
    }
}