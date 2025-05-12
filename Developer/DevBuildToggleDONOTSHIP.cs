using UnityEngine;

/// <summary>
/// Disable the HUD to allow for cinematic shots to be taken in build
/// </summary>
public class DevBuildToggleDONOTSHIP : MonoBehaviour
{
    private Canvas _canvas;

    /// <summary>
    /// Grabs the canvas component
    /// </summary>
    private void Start()
    {
        _canvas = GetComponent<Canvas>();
        if (_canvas == null)
        {
            Debug.LogError("No canvas found on this object");
        }
    }

    /// <summary>
    /// On key combination toggle the canvas
    /// </summary>
    private void Update()
    {
        if (Input.GetKey(KeyCode.P) && Input.GetKey(KeyCode.Keypad7) && Input.GetKeyDown(KeyCode.M))
        {
            _canvas.enabled = !_canvas.enabled;
        }
    }
}