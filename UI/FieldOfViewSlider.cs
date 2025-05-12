using Cinemachine;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Handles the FOV Slider for the camera
/// </summary>
public class FieldOfViewSlider : MonoBehaviour
{
    [SerializeField][Range(60f, 90f)] private float fieldOfView = 60f;
    [SerializeField] private Slider fovSlider;
    [SerializeField] private TMP_Text fovText;
    
    // WHEN DOING MERGE IN ASSIGN THIS IN MAIN.UNITY
    [SerializeField] private CinemachineVirtualCamera cinemachineVirtualCamera;
    
    /// <summary>
    /// Holds the key for the FOV value in player prefs
    /// </summary>
    public const string FOV_KEY = "fovValue";
    
    /// <summary>
    /// Ensures the camera is assigned and sets the FOV to the value in player prefs
    /// </summary>
    private void Start()
    {
        #if UNITY_EDITOR
        if (cinemachineVirtualCamera == null && SceneManager.GetActiveScene().name != "Main Menu")
        {
            EditorUtility.DisplayDialog("Error", "The Camera has not been assigned in the FOV Slider on the Canvas!", "OK");
            Debug.LogError("The Camera has not been assigned in the FOV Slider on the Canvas!");
            EditorApplication.isPlaying = false;
        }
        #endif

        if (cinemachineVirtualCamera != null)
        {
            cinemachineVirtualCamera.m_Lens.FieldOfView = fieldOfView;
        }

        fovSlider.value = PlayerPrefs.GetFloat(FOV_KEY, 0.6f);
        
        // Assign the value to the mixer as well. Without this slider visually will be at 0 but the sound will be at 1.
        SetFOV(fovSlider.value);
    }

    /// <summary>
    /// Adds a listener to the slider
    /// </summary>
    private void Awake()
    {
        fovSlider.onValueChanged.AddListener(SetFOV);
    }
    
    /// <summary>
    /// Saves the FOV value to player prefs
    /// </summary>
    private void OnDisable()
    {
        PlayerPrefs.SetFloat(FOV_KEY, fovSlider.value);
    }

    /// <summary>
    /// Sets the FOV value to the camera and assigns the UI text value
    /// </summary>
    /// <param name="fovValue">The FOV value to set the camera to</param>
    private void SetFOV(float fovValue)
    {
        fovValue *= 100;
        fieldOfView = fovValue;
        var roundedValue = Mathf.Round(fieldOfView);
        fovText.text = roundedValue.ToString();
        
        if (cinemachineVirtualCamera != null)
        {
            cinemachineVirtualCamera.m_Lens.FieldOfView = fieldOfView;
        }
    }
}
