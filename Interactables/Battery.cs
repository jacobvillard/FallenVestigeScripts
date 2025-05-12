using Interactables;
using Inventory;
using Managers;
using UnityEngine;

/// <summary>
/// Handles the interaction with the battery
/// </summary>
public delegate void UpdateBatteryState(int batteryIndex);
public class Battery : ItemInteraction {
    
    //Event for updating the battery state
    public event UpdateBatteryState updateBatteryState;
    private BatteryStatus currentBatteryStatus;

    //The index of the battery
    [SerializeField] private int batteryIndex;
    
    //The item component
    private ItemComponent itemComponent;
    
    // Start is called before the first frame update
    private void Start() {
        itemComponent = GetComponent<ItemComponent>(); //Get the item component
        BatteryStatusChange(); //Check the battery status
    }
    
    /// <summary>
    /// Override the interact method
    /// </summary>
    public override void Interact() {
        //Invoke the event
        updateBatteryState?.Invoke(batteryIndex);
        
        // todo battey
        //Set the current battery index
        //InventoryManager.Instance.currentBatteryIndex = batteryIndex;
        
        //Call the base interact method
        base.Interact();
    }

    /// <summary>
    /// Checks if the battery has been used and destroys it if it has
    /// </summary>
    private void BatteryStatusChange() {
        if (CompletionManager.Instance.usedBatteryIndices.Contains(batteryIndex) ||(CompletionManager.Instance.HeldBattery == batteryIndex)) {
            Destroy(gameObject);
        }
    }
}
