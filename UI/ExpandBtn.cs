using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Expands a rect transform
/// </summary>
public class ExpandBtn : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    
    // TODO: [RenameVariables]
    private RectTransform rectTransform;
    private Vector2 originalSize;
    
    [SerializeField] private float targetWidth = 450; 
    [SerializeField] private float animationDuration = 0.2f; 
    
    //Original values
    private float originalHeight;
    private float originalWidth;
    
    /// <summary>
    /// Grab the rect transform and set the original values
    /// </summary>
    private void Start() {
        rectTransform = GetComponent<RectTransform>();
        
        //Store original values
        var sizeDelta = rectTransform.sizeDelta;
        originalHeight = sizeDelta.y;
        originalWidth = sizeDelta.x;
    }
    
    /// <summary>
    /// Set the rect to its to original size, this is in case it was closed mid-animation and did not get reset
    /// </summary>
    private void OnEnable() {
        //Set it to original size, this is in case it was closed mid-animation and did not get reset
        if(rectTransform != null)
            rectTransform.sizeDelta = new Vector2(originalWidth, originalWidth);
    }

    /// <summary>
    /// Set the rect to its to original size, this is in case it was closed mid-animation and did not get reset
    /// </summary>
    private void OnDisable() {
        //Set it to original size, this is in case it was closed mid-animation and did not get reset
        if(rectTransform != null)
            rectTransform.sizeDelta = new Vector2(originalWidth, originalWidth);
    } 
       
    /// <summary>
    /// When the pointer enters the button, animate the button size
    /// </summary>
    /// <param name="eventData">The pointer event</param>
    public void OnPointerEnter(PointerEventData eventData) {
        //Stop other coroutines, aka stop the shrink
        StopAllCoroutines();

        StartCoroutine( AnimateButtonSizeWidth(targetWidth) );
    }

    /// <summary>
    /// When the pointer exits the button, animate the button size
    /// </summary>
    /// <param name="eventData">The pointer event</param>
    public void OnPointerExit(PointerEventData eventData) {
        //Stop other coroutines, aka stop the grow
        StopAllCoroutines(); 
        
        StartCoroutine(AnimateButtonSizeWidth(originalWidth));
    }

    /// <summary>
    /// Animate the button size width
    /// </summary>
    /// <param name="width">The width that the button is being animated to</param>
    /// <returns>Enumerator that waits for the end of a frame before continuing</returns>
    private IEnumerator AnimateButtonSizeWidth(float width) {
        var elapsedTime = 0f;
        var currentSize = rectTransform.sizeDelta;

        //Animation here
        while (elapsedTime < animationDuration) {
            elapsedTime += Time.unscaledDeltaTime;
            rectTransform.sizeDelta = Vector2.Lerp(currentSize, new Vector2(width, originalHeight), elapsedTime / animationDuration);
            yield return null; 
        }

        //Set to the final size
        rectTransform.sizeDelta = new Vector2(width, originalHeight);
    }
}
