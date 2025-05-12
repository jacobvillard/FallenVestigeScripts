using Interfaces_ICommand = Managers.Interfaces.ICommand;
using UnityEngine;

namespace Inventory.Commands {
    
    /// <summary>
    /// The command to select an item
    /// </summary>
    public class SelectItemCommand : Interfaces_ICommand
    {
        private InventoryManager _inventoryManager; //Reference to the inventory manager
        private int _index; //The index of the item we want to select
        private bool _toggleInventoryUI; // Bool to toggle the inventory UI


        /// <summary>
        /// Constructor for the SelectItemCommand
        /// </summary>
        /// <param name="inventoryManager">Reference to the inventory manager</param>
        /// <param name="index">The index of the item we want to select</param>
        /// <param name="toggleInventoryUI">Bool to toggle the inventory UI</param>
        public SelectItemCommand(InventoryManager inventoryManager, int index, bool toggleInventoryUI) {
            _inventoryManager = inventoryManager;
            _index = index;
            _toggleInventoryUI = toggleInventoryUI;
        }

        /// <summary>
        /// Execute the command
        /// </summary>
        /// <returns></returns>
        public bool Execute()
        {
            return EquipItem(_index, _toggleInventoryUI);
        }
        
        /// <summary>
        /// Equips an item to the player
        /// </summary>
        /// <param name="index">The index of the item to select</param>
        private bool EquipItem(int index, bool toggleInventoryUI) 
        {
            //Get the inventory slots
            var inventorySlots = _inventoryManager.inventorySlots;
            var currentEquippedItem = _inventoryManager.CurrentEquippedItem;
            var itemSpawnPosition = _inventoryManager.ItemSpawnPosition;
            
            //Get the item from the inventory slot
            var item = inventorySlots[index].item;
            
           
            if (item == null) 
            {
                //Holster the item
                if (toggleInventoryUI) 
                {
                    _inventoryManager.HolsterItem(true);
                    _inventoryManager.ShouldReenableCrosshair = false;
                    
                }
                
                //Return if the item is null
                return false;
            }
            else 
            {
                //Set the crosshair to true
                _inventoryManager.ShouldReenableCrosshair = true;
            }
            
        
            //If the player already has an item equipped holster it
            if (currentEquippedItem != null) 
            {
                //Return if the item is the same as the current equipped item
                if (item == currentEquippedItem.GetComponentInChildren<ItemComponent>().ItemData &&
                    currentEquippedItem.activeInHierarchy) 
                {
                    Debug.Log("Item already equipped");
                    return false;
                }
                
                //Holster the item
                _inventoryManager.HolsterItem(true);
            }
            
            // Toggle the inventory UI
            if(toggleInventoryUI) _inventoryManager.ToggleInventoryUI(false);
            
            //Attempt to retrieve the item from the pool
            var newItem = _inventoryManager.GetPooledItem(item);
        
            //If the item is null
            if (newItem == null) 
            {
                //Add new item by instantiation
                newItem = _inventoryManager.InstantiateItem(item.prefab, itemSpawnPosition);
                
                //Set item local position
                newItem.transform.localPosition = Vector3.zero;
                
                //Initialise item
                newItem.GetComponent<ItemComponent>().Initialize(item);
                
                //Turn collider off to prevent collisions
                newItem.GetComponent<Collider>().enabled = false;
                
                //Set the layer to fps mask so it can always be rendered on top
                newItem.layer = LayerMask.NameToLayer("fpsMask");
                foreach (Transform child in newItem.transform) {
                    if (child != null)child.gameObject.layer = LayerMask.NameToLayer("fpsMask");
                }
                
                //Add the item to the pool
                _inventoryManager.ItemPool.Add(newItem);
            }
            else 
            {
                //Recall item from pool
                newItem.transform.SetParent(itemSpawnPosition);         //Set the parent to the item spawn position
                newItem.transform.localPosition = Vector3.zero;         //Set the local position to zero
                newItem.transform.rotation = new Quaternion(0,0,0, 0);//Set the rotation to zero
                newItem.SetActive(true);                                //Set the item to active
            }
            
            //Set the current equipped item
            _inventoryManager.CurrentEquippedItem = newItem;  
            _inventoryManager.HolsterEnabled = false;
            _inventoryManager.Crosshair.SetActive(true);
            _inventoryManager.currentItemIndex = index;

            return true;

        }
    }
}
