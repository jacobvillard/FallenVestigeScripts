using TMPro;
using UnityEngine;

namespace UI {
    /// <summary>
    /// This class controls the background size of the interactable text.
    /// </summary>
    public class InteractableTextBackgroundController : MonoBehaviour 
    {
        private TextMeshProUGUI _text;
        [SerializeField] private RectTransform background;
        [SerializeField] private float padding = 20;
    
        /// <summary>
        /// Grab the text component and set the background size
        /// </summary>
        private void Start() {
            //Get the text component
            _text = GetComponent<TextMeshProUGUI>();
        
            //If the background is not set, log an error
            if(background == null) {
                Debug.LogError("Background is not set for the interactable text.");
                return;
            }
        
            //Set the size of the background to the size of the text
            background.sizeDelta = new Vector2(_text.preferredWidth + padding, _text.preferredHeight + padding);
        
            //Set the game object to inactive
            background.gameObject.SetActive(false);
        }

        /// <summary>
        /// Set the background to active when the object is enabled and sizes it
        /// </summary>
        private void OnEnable() {
            background.gameObject.SetActive(true);
            if(_text == null) {
                _text = GetComponent<TextMeshProUGUI>();
            }
            background.sizeDelta = new Vector2(_text.preferredWidth + padding, _text.preferredHeight + padding);
        }
    
        /// <summary>
        /// Set the background to inactive when the object is disabled
        /// </summary>
        private void OnDisable() {
            background.gameObject.SetActive(false);
        }
    }
}
