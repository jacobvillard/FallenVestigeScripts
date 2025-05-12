using System.Collections.Generic;
using Managers;
using Sirenix.OdinInspector;
using UnityEngine;

// Delegate to handle door power events
public delegate void DoorPowered(int doorNumber);

/// <summary>
/// Handles the door state and power
/// </summary>
public class Door : ObjectiveTriggerBase {
    
    /// <summary>
    /// Event that triggers when the door is powered
    /// </summary>
    public DoorPowered DoorPowered; 
    
    // Door number for identification
    [SerializeField] private int doorNumber;
    
    // Enum to represent the door state
    public enum DoorState
    {
        Powered,
        NotPowered
    }

    /// <summary>
    /// State of the door
    /// </summary>
    public DoorState doorState = DoorState.NotPowered;
    
    [Header("Objective Handling")]
    [SerializeField] private bool isHandlingObjectives; //flag to check if the door is handling objectives
    [SerializeField] private bool isMiniObjective; //flag to check if the door is a mini objective
    [SerializeField] private int objectiveIdentifier; //Identifier for the objective
    [SerializeField] private int batteryDeposRequired = 1; //Batteries required to power the door
    [SerializeField] private int currentBatteryDepos = 0; //Current batteries deposited
    [SerializeField] private List<Animation> doorAnimator; //List of animations for the door

    /// <summary>
    /// Open the door when the player has inserted the correct amount of batteries
    /// </summary>
    [Button]
    public virtual void EnableDoorPower()
    {
        doorState = DoorState.Powered; //Set the door state to powered
        //DoorPowered?.Invoke(doorNumber);

        // Play animation on the first child
        //doorAnimator[0].GetComponent<Animation>().Play();
        // Play animation on the second child
        foreach (var animObj in doorAnimator)
        {
            animObj.Play();
        }

        //If the door is handling objectives, complete the objective
        if (isHandlingObjectives)
        {
            base.CompleteObjective(objectiveIdentifier, isMiniObjective);
        }
    }


    /// <summary>
    /// Sets partial power to the door
    /// </summary>
    public void PartialDoorPower()
    {
        //Debug.LogError("Partial door power");
        
        //If batteries is less than required, increase the current battery deposits
        if (currentBatteryDepos < batteryDeposRequired)
        {
            currentBatteryDepos++;
        }
        
        //If the current battery deposits is equal to the required amount, enable door power
        if (currentBatteryDepos >= batteryDeposRequired)
        {
            EnableDoorPower();
        }
    }
}
