using System.Collections;
using System.Collections.Generic;
using Inventory;
using Managers;
using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Handles the input of batteries to open doors
/// </summary>
public class BatteryInputSwitch : ObjectiveTriggerBase, IInteractable
{
    [SerializeField] private Door door;                         // The door that the battery input switch is connected to
    [SerializeField] private Item batteryItem;                  // The battery item that is needed to open the door
    [SerializeField] private int amountOfBatteriesNeeded = 1;   // The amount of batteries needed
    [SerializeField] private GameObject batteryObject;          // The battery object that is shown when the door is powered
    private int _currentAmountOfBatteries = 0;                  // The current amount of batteries that have been input
    private bool _canInteract = true;                           // Boolean to check if the player can interact with the switch

    [Header("Objective Handling")]
    [SerializeField] private bool handlingObjective;       // Boolean to check if the switch is handling an objective
    [SerializeField] private bool isMiniObjective;      // Boolean to check if the switch is handling a mini objective
    [SerializeField] private int objectiveIdentifier;     // The identifier for the objective
    
    
    /// <summary>
    /// Current amount of batteries 
    /// </summary>
    public int CurrentAmountOfBatteries
    {
        get => _currentAmountOfBatteries;
        set => _currentAmountOfBatteries = value;
    }

    /// <summary>
    /// Reference to the door
    /// </summary>
    [SerializeField] private bool nonSpaceshipDoor;
    
    private void Start()
    {
        // Check if the door is powered
        StartCoroutine(CheckOnDelay());
    }
    
    /// <summary>
    /// Checks if the door is powered
    /// </summary>
    /// <returns></returns>
    private IEnumerator CheckOnDelay()
    {
        // Wait for a short delay before checking the door
        yield return new WaitForSeconds(0.1f);
        
        // Check if the current amount of batteries is greater than or equal to the amount of batteries needed
        if (_currentAmountOfBatteries >= amountOfBatteriesNeeded)
        {
            //If not spaceship door
            if (nonSpaceshipDoor)
            {
                //Enable the door power
                door.EnableDoorPower();
                _canInteract = false;
                batteryObject.SetActive(true);
            }
            else if (!nonSpaceshipDoor)
            {
                //Enable the door power
                door.PartialDoorPower();
                _canInteract = false;
                batteryObject.SetActive(true);
            }
        }
    }

    //Boolean to check if the battery has been removed
    private bool batteryRemoved;
    
    /// <summary>
    /// Handles the interaction with the battery input switch
    /// </summary>
    public void Interact()
    {
        // Return if the player can't interact
        if (!_canInteract)
        {
            return;
        }

        // Check if batteries are in inventory
        if (!InventoryManager.Instance.CheckForItemDupe(batteryItem))
        {
            return;
        }

        // Don't add more batteries than needed
        if (_currentAmountOfBatteries < amountOfBatteriesNeeded)
        {
            // Remove one battery from the inventory
            _currentAmountOfBatteries++; // Increment the current amount of batteries 
            InventoryManager.Instance.HolsterItem(batteryItem); //Holster the item
            InventoryManager.Instance.RemoveItem(batteryItem, 1, -1); // Remove the item from the inventory

            // Check if the required number of batteries is reached
            if (_currentAmountOfBatteries >= amountOfBatteriesNeeded)
            {
                // If not the spaceship door
                if (nonSpaceshipDoor)
                {
                    // Enable the door power
                    door.EnableDoorPower();
                }
                else if (!nonSpaceshipDoor)
                {
                    // Enable the door power
                    door.PartialDoorPower();
                }

                // Check if the switch is handling an objective
                if (handlingObjective)
                {
                    //Debug.LogError("Shouldve called base");
                    base.CompleteObjective(objectiveIdentifier, isMiniObjective);
                    CompletionManager.Instance.OneTimeWeaponsList(objectiveIdentifier);
                }
                
                _canInteract = false; //Reset the can interact flag
                batteryObject.SetActive(true); // Show the battery object in the battery input switch
            }
        }
    }
}
