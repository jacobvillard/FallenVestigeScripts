using UnityEngine;

/// <summary>
/// Handles the flickering of a light
/// </summary>
public class FlickerLight : MonoBehaviour
{
    [SerializeField] private Light flickerLight; // Assign the Light component in Inspector
    [SerializeField] private float minIntensity = 400f; // Minimum light intensity
    [SerializeField] private float maxIntensity = 600f; // Maximum light intensity
    [SerializeField] private float flickerSpeed = 0.1f; // Time between flickers
    [SerializeField] private float minFlickerSpeed = 0.05f; // Minimum flicker speed
    [SerializeField] private float maxFlickerSpeed = 0.2f; // Maximum flicker speed

    // TODO: [RenameVariables]
    private float nextFlickerTime;

    /// <summary>
    /// Grab the light component and set the next flicker time
    /// </summary>
    private void Start() {
        if (flickerLight == null)
            flickerLight = GetComponent<Light>(); 

        nextFlickerTime = Time.time + Random.Range(minFlickerSpeed, maxFlickerSpeed);
    }

    /// <summary>
    /// Handle the flickering of the light
    /// </summary>
    private void Update() {
        if (!(Time.time >= nextFlickerTime)) return;
        flickerLight.intensity = Random.Range(minIntensity, maxIntensity);
        nextFlickerTime = Time.time + Random.Range(minFlickerSpeed, maxFlickerSpeed); 
    }
}
