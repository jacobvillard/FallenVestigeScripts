using UnityEngine;

/// <summary>
/// Manages the post explosion light
/// </summary>
public class PostExplosionLight : MonoBehaviour
{
    private Light _light;
    [SerializeField] private float randomIntensityMultiplier = 1000f;
    [SerializeField] private float fadeSpeed = 50f;
    
    /// <summary>
    /// Grab the light component
    /// </summary>
    private void Start()
    {
        _light = GetComponent<Light>();
    }
    
    /// <summary>
    /// Change the light intensity over time to eventually fade out
    /// </summary>
    private void Update()
    {
        _light.intensity = Random.Range(1, 3) * randomIntensityMultiplier;
        randomIntensityMultiplier -= fadeSpeed * Time.deltaTime;
    }
}
