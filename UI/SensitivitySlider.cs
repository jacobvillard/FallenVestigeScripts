using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    /// <summary>
    /// Handles the sensitivity slider for the camera
    /// </summary>
    public class SensitivitySlider : MonoBehaviour
    {
        [SerializeField][Range(1f, 10f)] private float sensitivity = 4f;
        private Player.Player _player;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private TMP_Text sensitivityText;
    
        /// <summary>
        /// The key for the sensitivity in player prefs
        /// </summary>
        public const string SENSITIVITY_KEY = "sensitivity";
    
        /// <summary>
        /// Ensures the player controller is assigned and sets the sensitivity to the value in player prefs
        /// </summary>
        private void Start()
        {
            _player = FindObjectOfType<Player.Player>();

            sensitivitySlider.value = PlayerPrefs.GetFloat(SENSITIVITY_KEY, 0.7f);
        
            if (_player == null)
            {
                return;
            }
        
            _player.CameraRotationSpeed = sensitivity;
        }

        /// <summary>
        /// Adds a listener to the slider
        /// </summary>
        private void Awake()
        {
            sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        }
    
        /// <summary>
        /// Saves the sensitivity value to player prefs
        /// </summary>
        private void OnDisable()
        {
            PlayerPrefs.SetFloat(SENSITIVITY_KEY, sensitivitySlider.value);
        }

        /// <summary>
        /// Sets the sensitivity value to the player controller and assigns the UI text value
        /// </summary>
        /// <param name="sensitivityValue">The sensitivity value to set</param>
        private void SetSensitivity(float sensitivityValue)
        {
            sensitivityValue *= 10;
            var roundedValue = Mathf.Round(sensitivityValue);
            sensitivity = roundedValue;
            sensitivityText.text = sensitivity.ToString();

            if (_player == null)
            {
                return;                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            
            }
        
            // playerController.camRotSpeed = sensitivity;
            _player.CameraRotationSpeed = sensitivity;
        }
    }
}
