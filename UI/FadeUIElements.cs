using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI 
{
    /// <summary>
    /// Displays UI elements and fades them out
    /// </summary>
    public class FadeUIElements : MonoBehaviour 
    {
        [SerializeField]private Image uiImage;                  // The UI Image to fade
        [SerializeField]private Image uiImage2;                 // The UI Image to fade
        [SerializeField]private TextMeshProUGUI textMeshPro1;   // The first TextMeshPro component
        [SerializeField]private TextMeshProUGUI textMeshPro2;   // The second TextMeshPro component
        [SerializeField] private float fadeDuration = 3f;       // Duration of the fade 
        [SerializeField] private float fadeDurationText = 2f;   // Duration of the fade 
    
        /// <summary>
        /// Calls the fade out coroutine
        /// </summary>
        private void Start() {
            // Start the fade coroutine
            StartCoroutine(FadeOut());
        }
        
        /// <summary>
        /// Fades out the UI elements
        /// </summary>
        /// <returns>Enumerator that waits for 2f before continuing</returns>
        private IEnumerator FadeOut() {
            // Get the starting colors
            var imageColor = uiImage.color;
            var imageColor2 = uiImage2.color;
            
            yield return new WaitForSeconds(2f);

            // Record the start time
            var startTime = Time.time;

            while (Time.time < startTime + fadeDuration) {
                // Calculate the alpha based on the elapsed time
                var t = (Time.time - startTime) / fadeDuration;
                var text = (Time.time - startTime) / fadeDurationText;
                var newAlpha = Mathf.Lerp(1f, 0f, t);
                var textNewAlpha = Mathf.Lerp(1f, 0f, text);
                
                // Update the alpha of the image
                imageColor.a = textNewAlpha;
                uiImage.color = imageColor;
                
                imageColor2.a = newAlpha;
                uiImage2.color = imageColor2;


                // Wait for the next frame
                yield return null;
            }

            // Ensure everything is fully transparent at the end
            imageColor.a = 0f;
            uiImage.color = imageColor;
            
            imageColor2.a = 0f;
            uiImage2.color = imageColor2;
            
            DestroyThis();
        }

        /// <summary>
        /// Destroy this game object
        /// </summary>
        public void DestroyThis() {
            Destroy(gameObject);
        }
    }
}
