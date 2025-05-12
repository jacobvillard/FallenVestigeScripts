using System.Collections;
using UI;
using UnityEngine;

/// <summary>
/// Expands a rect transform for log messages
/// </summary>
public class ExpandLogBtn : MonoBehaviour 
{
    // TODO: [RenameVariables]
    private RectTransform rectTransform;
    private Vector2 originalSize;
    
    [SerializeField] private float targetHeight = 5; 
    [SerializeField] private float animationDuration = 0.2f; 
    
    //Original values
    private float originalHeight;
    private float originalWidth;
    private bool isExpanded;

    /// <summary>
    /// Grab the rect transform and set the original values
    /// </summary>
    private void Start() {
        
        rectTransform = GetComponent<RectTransform>();
        
        //Store original values
        var sizeDelta = rectTransform.sizeDelta;
        originalHeight = 100f;
        originalWidth = sizeDelta.x;
    }
    
    /// <summary>
    /// Set the rect to its to original size, this is in case it was closed mid-animation and did not get reset
    /// </summary>
    private void OnEnable() {
        if(rectTransform != null)
            rectTransform.sizeDelta = new Vector2(originalWidth, originalHeight);
    }

    /// <summary>
    /// Set the rect to its to original size, this is in case it was closed mid-animation and did not get reset
    /// </summary>
    private void OnDisable() {
        if(rectTransform != null)
            rectTransform.sizeDelta = new Vector2(originalWidth, originalHeight);
            
        isExpanded = false;
    } 
    
    /// <summary>
    /// Expand the button
    /// </summary>
    public void ExpandButton() {
        //Stop other coroutines, aka stop the shrink
        StopAllCoroutines();

        StartCoroutine(!isExpanded ? AnimateButtonSizeHeight(targetHeight) : AnimateButtonSizeHeight(originalHeight));
        isExpanded = !isExpanded;
    }
    
    /// <summary>
    /// Animate the button size height
    /// </summary>
    /// <param name="height">The height of the button</param>
    /// <returns>Enumerator that waits for the end of a frame before continuing</returns>
    private IEnumerator AnimateButtonSizeHeight(float height) {
        
        if(!isExpanded) {
            //Get the height of the text components
            var textComponents = GetComponentsInChildren<TMPro.TextMeshProUGUI>();
            foreach (var text in textComponents) {
                var textRectTransform = text.GetComponent<RectTransform>();
                if (textRectTransform != null) {
                    height += text.preferredHeight;
                }
            }
        }
        
        var elapsedTime = 0f;
        var currentSize = rectTransform.sizeDelta;

        //Animation here
        while (elapsedTime < animationDuration) {
            elapsedTime += Time.unscaledDeltaTime;
            rectTransform.sizeDelta = Vector2.Lerp(currentSize, new Vector2(originalWidth, height), elapsedTime / animationDuration);
            yield return null; 
        }

        //Set to the final size
        rectTransform.sizeDelta = new Vector2(originalWidth, height);
        
        //Resize the parent
        transform.parent.GetComponent<DynamicSizing>().AdjustScrollRectHeightIndividual();
    }
}
