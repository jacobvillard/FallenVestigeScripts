using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//https://discussions.unity.com/t/tint-multiple-targets-with-single-button/556754/7
/// <summary>
/// Handles the multi image toggle
/// </summary>
public class MultiImageToggle : Toggle
{
    /// <summary>
    /// Depending on the state of the toggle, change the color of the graphic
    /// </summary>
    /// <param name="state">The selection state</param>
    /// <param name="instant">Whether it should happen immediately</param>
    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        var targetColor =
            state == SelectionState.Disabled ? colors.disabledColor :
            state == SelectionState.Highlighted ? colors.highlightedColor :
            state == SelectionState.Normal ? colors.normalColor :
            state == SelectionState.Pressed ? colors.pressedColor :
            state == SelectionState.Selected ? colors.selectedColor : Color.white;

        foreach (var graphicTarget in GetComponentsInChildren<Graphic>())
        {
            //Skip the graphic that is the toggle itself
            if (graphicTarget == this.graphic && isOn) continue; 
            
            graphicTarget.CrossFadeColor(targetColor, instant ? 0f : colors.fadeDuration, true, true);
        }
    }
    
    /// <summary>
    /// Handle mouse click or touch input
    /// </summary>
    /// <param name="eventData">The pointer event</param>
    public override void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData); // Call base to keep normal toggle behavior

        if (!isOn) // If the toggle was turned OFF, deselect it
        {
            EventSystem.current.SetSelectedGameObject(null);
            graphic.gameObject.SetActive(false);
        }
        else {
            graphic.gameObject.SetActive(true);
        }
    }
}