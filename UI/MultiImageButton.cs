using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//https://discussions.unity.com/t/tint-multiple-targets-with-single-button/556754/7
/// <summary>
/// Handles the multi image button
/// </summary>
public class MultiImageButton : Button
{
    // TODO: [RenameVariables]
    [SerializeField] private List<Graphic> ExcludedGraphics = new List<Graphic>();
    
    /// <summary>
    /// Transition the color of the button based on the state
    /// </summary>
    /// <param name="state">The selection state</param>
    /// <param name="instant">Whether it should be instant</param>
    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        var targetColor =
            state == SelectionState.Disabled ? colors.disabledColor :
            state == SelectionState.Highlighted ? colors.highlightedColor :
            state == SelectionState.Normal ? colors.normalColor :
            state == SelectionState.Pressed ? colors.pressedColor :
            state == SelectionState.Selected ? colors.selectedColor : Color.white;
        
        // Apply the target colour except to the excluded graphics
        foreach (var graphic in GetComponentsInChildren<Graphic>())
        {
            if (ExcludedGraphics.Contains(graphic)) continue;
            graphic.CrossFadeColor(targetColor, instant ? 0f : colors.fadeDuration, true, true);
        }
    }
}