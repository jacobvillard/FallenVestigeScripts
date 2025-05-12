using System.Collections;
using UnityEngine;

/// <summary>
/// Notifies the player of objective changes and item pickups
/// </summary>
public class Notification : MonoBehaviour {
    private RectTransform _rectTransform;                       // = GetComponent<RectTransform>();
    [SerializeField] private float animationDuration = 0.2f;    //the animation duration
    [SerializeField] private float targetWidth = 805;           //the target width of the notification
    private const float OriginalHeight = 100;                   //the original height of the notification
    private const float OriginalWidth = 300;                    //the original width of the notification

    /// <summary>
    /// Prepares the notification for animation
    /// </summary>
    private void Start() {
        //get the rect transform
        _rectTransform = GetComponent<RectTransform>();
        
        //Set it to original size, this is in case it was closed mid-animation and did not get reset
        _rectTransform.sizeDelta = new Vector2(OriginalWidth, OriginalHeight);
        
        //Start the animation
        StartCoroutine(AnimateNotification(targetWidth));
    }
    
    /// <summary>
    /// Animates the notification
    /// </summary>
    /// <param name="width">The width of the notification</param>
    /// <returns>Enumerator that waits for 0.1f before continuing</returns>
    private IEnumerator AnimateNotification(float width) {
        //Wait for 0.1 seconds
        yield return new WaitForSeconds(0.1f);
        
        //Set the elapsed time to 0
        var elapsedTime = 0f;
        var currentSize = _rectTransform.sizeDelta;

        //Open Animation here
        while (elapsedTime < animationDuration) {
            elapsedTime += Time.deltaTime;
            _rectTransform.sizeDelta = Vector2.Lerp(currentSize, new Vector2(width, OriginalHeight), elapsedTime / animationDuration);
            yield return null; 
        }

        //Set to the final size
        _rectTransform.sizeDelta = new Vector2(width, OriginalHeight);
        
        //Wait for 1 second
        yield return new WaitForSeconds(5);
        
        //Close the notification
        elapsedTime = 0f;
        currentSize = _rectTransform.sizeDelta;
        
        //Close Animation here
        while (elapsedTime < animationDuration) {
            elapsedTime += Time.deltaTime;
            _rectTransform.sizeDelta = Vector2.Lerp(currentSize, new Vector2(OriginalWidth, OriginalHeight), elapsedTime / animationDuration);
            yield return null; 
        }
        
        //Set to the final size
        _rectTransform.sizeDelta = new Vector2(OriginalWidth, OriginalHeight);
        
        //Destroy the notification
        Destroy(gameObject);
    }
}
