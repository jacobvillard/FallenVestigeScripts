using System.Collections.Generic;
using SaveSystem.NewSaveScripts;
using UnityEngine;

/// <summary>
/// This script is used to manage the breaker puzzle in the game. It handles the logic for pressing buttons,
/// checking if the correct sequence is followed, and triggering animations and events when the puzzle is completed.
/// </summary>
public class BreakerScript : MonoBehaviour {
    
    /// <summary>
    /// Reference to the buttons in the breaker puzzle
    /// </summary>
    public List<BreakerSwitch> btns;

    /// <summary>
    /// The correct sequence of button presses
    /// </summary>
    public List<int> code = new List<int> {4,1,2,3,5};
    
    /// <summary>
    /// Tracks the current index of the code
    /// </summary>
    public int currentIndex = 0;
    
    /// <summary>
    /// Indicates if the player has passed the breaker puzzle
    /// </summary>
    public bool passed = true;
    
    /// <summary>
    /// Reference to the animation component
    /// </summary>
    public Animation anim; 
    
    /// <summary>
    /// Reference to the spawn position updater
    /// </summary>
    public SceneSpawnPositionUpdater sceneSpawnPosition; 
    
    private GenericSaveComponent _genericSaveComponent;  //Reference to the save component

    /// <summary>
    /// Grabs the scene spawn position updater and the generic save components
    /// </summary>
    protected virtual void Start()
    {
        //Initialize the animation component and spawn position updater
        sceneSpawnPosition = FindObjectOfType<SceneSpawnPositionUpdater>();
        
        //Initialize the animation component
        _genericSaveComponent = GetComponent<GenericSaveComponent>();
    }

    /// <summary>
    /// This method is called when a button is pressed. It checks if the button pressed is the correct one in the
    /// sequence and updates the current index accordingly.
    /// </summary>
    /// <param name="buttonPressed">The number of the switch that was pressed - identifier</param>
    public void ButtonPress(int buttonPressed)
    {
        //This method allows for an incorrect press of the first button to be ignored, only resetting the breaker if
        //the player presses a button that is not the first in the sequence
        
        //Check if the button pressed is the correct one in the sequence
        if (buttonPressed == code[currentIndex] && passed) {
            Debug.LogError("Button " + buttonPressed + " correctly pressed");
            currentIndex++;
            if (currentIndex == code.Count) {
                Debug.LogError("Breaker complete");
                PassedBreaker();
                _genericSaveComponent.tripped = true;
            }
        }
        //If the button pressed is not the correct one, check if it's the first button
        else if (currentIndex == 0) {
            Debug.LogError("Button " + buttonPressed + " incorrectly pressed");
            passed = false;
            currentIndex++;
        }
        //If the button pressed is not the correct one and it's not the first button, reset the breaker
        else {
            Debug.LogError("we reset");
            Invoke(nameof(ResetBreaker), 0.1f);
        }
    }

    /// <summary>
    /// Called when the breaker puzzle is completed. Plays the animation and updates the spawn position.
    /// </summary>
    public virtual void PassedBreaker()
    {
        anim.Play();
        sceneSpawnPosition.UpdateSpawnPosition(sceneSpawnPosition.secondarySpawnLocation.transform);
    }

    /// <summary>
    /// Resets the breaker puzzle. Sets the current index to 0, sets passed to true, and resets all buttons.
    /// </summary>
    protected void ResetBreaker() {
        passed = true;
        currentIndex = 0;
        foreach (BreakerSwitch btn in btns) 
        {
            btn.ResetSwitch();
        }
    }
}
