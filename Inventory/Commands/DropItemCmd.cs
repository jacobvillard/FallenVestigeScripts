using Managers;
using UnityEngine;
using Interfaces_ICommand = Managers.Interfaces.ICommand;

namespace Inventory.Commands {
    
    /// <summary>
    /// A command to drop an item
    /// </summary>
    public class DropItemCmd : Interfaces_ICommand
    {
        private InventoryManager _inventoryManager; //Reference to the inventory manager
        private int _index; //The item we are adding


        /// <summary>
        /// The constructor for the AddItemCommand
        /// </summary>
        /// <param name="inventoryManager">Reference to the inventory manager</param>
        /// <param name="index">The index which we want to drop</param>
        public DropItemCmd(InventoryManager inventoryManager, int index) {
            _inventoryManager = inventoryManager;
            _index = index;

        }
        
        /// <summary>
        /// Execute the command
        /// </summary>
        /// <returns>Returns the success of adding the item(s)</returns>
        public bool Execute()
        {
            // Drop the item from the inventory
            return DropItemFromInventory(_index);
        }
        
        /// <summary>
        /// Drop item from inventory
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        private bool DropItemFromInventory(int index) 
        {
            // Get the inventory slots
            var inventorySlots = _inventoryManager.inventorySlots;

            // Get the item from the inventory slot
            var item = inventorySlots[index].item;
            
            // If the item is null return
            if (item == null) return false;

            // Holster the item if it equipped
            if(_inventoryManager.CurrentEquippedItem != null)
            {
                var curItem = _inventoryManager.CurrentEquippedItem.GetComponent<ItemComponent>().ItemData;
                if (item == curItem) 
                {
                    _inventoryManager.HolsterItem(true);
                }
            }
           
            
            // Drop the item(s)
            for (var i = 0; i < inventorySlots[index].stackSize; i++) 
            {
                var droppedItem = _inventoryManager.InstantiateItem(item.pickupPrefab, _inventoryManager.ItemSpawnPosition); // Instantiate the item prefab
                droppedItem.transform.SetParent(null); // Set the parent to null
                droppedItem.transform.position = _inventoryManager.ItemSpawnPosition.position;  // Set the position of the item
                droppedItem.name = item.itemName; // Set the name of the item
            }
            
            // Remove the item from the inventory
            _inventoryManager.RemoveItem(item, inventorySlots[index].stackSize, index);
            
            
            // Play the item drop sound
            InventoryManager.Instance.sfxComponent.PlaySound(InventoryManager.Instance.sfxComponent.SoundAssets.GetRandomSoundWithRange(1,3));
            
            // Return true
            return true;
        }
    }
}
