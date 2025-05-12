using UnityEngine;
using TMPro;

/// <summary>
///Displays the compass direction in the UI [Obsolete]
/// </summary>
public class CompassDisplay : MonoBehaviour 
{
    // TODO: [RenameVariables]
    /// <summary>
    /// The compass text to be applied
    /// </summary>
    public TextMeshProUGUI compassText;
    private Transform playerTransform; 

    /// <summary>
    /// Assign components if they are null
    /// </summary>
    private void Start() {
        // Find the player's transform if it's not already assigned
        if (playerTransform == null)
            playerTransform = Camera.main.transform.parent;
        
        // Find the TextMeshProUGUI component if it's not already assigned
        if(compassText == null)
            compassText = GetComponent<TextMeshProUGUI>();
    }

    /// <summary>
    /// Update the compass text every frame
    /// </summary>
    private void Update() {
        UpdateCompassText();
    }

    /// <summary>
    /// Update the compass text to show the player's direction
    /// </summary>
    private void UpdateCompassText() {
        // Get the angle of the player's forward direction
        var angle = playerTransform.eulerAngles.y;

        // Determine the cardinal direction
        var direction = GetCompassDirection(angle);

        // Format the text as "123° NW" or similar
        compassText.text = $"{angle:0}° {direction}";
    }

    /// <summary>
    /// Returns the cardinal direction based on the angle
    /// </summary>
    /// <param name="angle">The angle at which the compass is facing</param>
    /// <returns>The direction of the compass</returns>
    private string GetCompassDirection(float angle) {
        // Normalize the angle to 0-360 degrees
        angle = Mathf.Repeat(angle, 360f);

        // Determine the compass direction based on the angle
        switch (angle) {
            
            case >= 337.5f:
            case < 22.5f:
                return "N";
            case >= 22.5f and < 67.5f:
                return "NE";
            case >= 67.5f and < 112.5f:
                return "E";
            case >= 112.5f and < 157.5f:
                return "SE";
            case >= 157.5f and < 202.5f:
                return "S";
            case >= 202.5f and < 247.5f:
                return "SW";
            case >= 247.5f and < 292.5f:
                return "W";
            case >= 292.5f and < 337.5f:
                return "NW";
            default:
                return ""; // Fallback, though we should never reach here
        }
    }
}