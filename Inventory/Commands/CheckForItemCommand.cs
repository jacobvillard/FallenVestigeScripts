using Inventory;
using Inventory.Button;
using UnityEngine;
using Interfaces_ICommand = Managers.Interfaces.ICommand;
namespace Inventory.Commands {
    public class CheckForItemCommand : Interfaces_ICommand
    {

        private InventoryManager _inventoryManager; //Reference to the inventory manager
        private Item _item; //The item we are removing
        private int _quantity; //The quantity of the item we want to remove
        private int _slot; //The slot we want to remove the item from

        /// <summary>
        /// Constructor for the RemoveItemCommand
        /// </summary>
        /// <param name="inventoryManager">Reference to the inventory manage</param>
        /// <param name="item">The item we are removing</param>
        /// <param name="quantity">The quantity of the item we want to remove</param>
        /// <param name="slot">The slot we want to remove the item from</param>
        public CheckForItemCommand(InventoryManager inventoryManager, Item item)
        {
            _inventoryManager = inventoryManager;
            _item = item;

        }

        /// <summary>
        /// Execute the command
        /// </summary>
        /// <returns></returns>
        public bool Execute()
        {
            return CheckForItemInInventory(_item);
        }

        /// <summary>
        /// Remove an item from inventory, Namely the alien battery
        /// </summary>
        /// <param name="item"></param>
        private bool CheckForItemInInventory(Item item)
        {
            // Get the inventory slots
            var inventorySlots = _inventoryManager.inventorySlots;
            
            for (var i = 0; i < inventorySlots.Length; i++)
            {
                // Check if the item is the same and the stack is not full
                if (inventorySlots[i].item == item)
                {
                    return true;
                }

                
            }

            return false;



        }

        
    }

}
