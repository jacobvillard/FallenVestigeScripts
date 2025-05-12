using UnityEngine;
using System.Collections;

/// <summary>
/// Handles the flickering of a light source.
/// </summary>
public class LightFlicker : MonoBehaviour
{
    // TODO: [RenameVariables]
    [SerializeField] private float minOffTime = 1f;
    [SerializeField] private float maxOffTime = 3f;
    [SerializeField] private float minOnTime = 2f;
    [SerializeField] private float maxOnTime = 5f;
    [SerializeField] private float fadeSpeed = 1f; 
    
    [SerializeField] private GameObject lightObject;
    
    private Light _light;
    private bool isActive = false;

    /// <summary>
    /// Starts the flickering coroutine and grabs the light component.
    /// </summary>
    private void Start()
    {
        StartCoroutine(ToggleObjectCoroutine());
        _light = lightObject.GetComponent<Light>();
    }

    /// <summary>
    /// Handles the calls of the flickering coroutine.
    /// </summary>
    /// <returns>Enumerator after the offTime</returns>
    private IEnumerator ToggleObjectCoroutine()
    {
        while (true)
        {  
            var offTime = Random.Range(minOffTime, maxOffTime);
            yield return new WaitForSeconds(offTime);
           
            yield return StartCoroutine(FadeLightIntensity(0f, 7f));
            
            var onTime = Random.Range(minOnTime, maxOnTime);
            yield return new WaitForSeconds(onTime);
           
            yield return StartCoroutine(FadeLightIntensity(7f, 0f));
        }
        // ReSharper disable once IteratorNeverReturns
    }
    
    /// <summary>
    /// Fades the light intensity from start to end over time.
    /// </summary>
    /// <param name="startIntensity">The starting intensity of the light</param>
    /// <param name="endIntensity">The ending intensity of the light</param>
    /// <returns>Enumerator that waits a single frame before continuing</returns>
    private IEnumerator FadeLightIntensity(float startIntensity, float endIntensity)
    {
        // TODO: [RenameVariables]
        var timeElapsed = 0f;
        var currentIntensity = startIntensity;

        // Fading effect
        while (timeElapsed < 1f)
        {
            timeElapsed += Time.deltaTime * fadeSpeed;
            currentIntensity = Mathf.Lerp(startIntensity, endIntensity, timeElapsed);
            _light.intensity = currentIntensity;
            yield return null;
        }

        _light.intensity = endIntensity; 
    }
}
