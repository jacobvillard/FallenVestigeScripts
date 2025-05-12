using Inventory.Button;
using UnityEngine;
using Interfaces_ICommand = Managers.Interfaces.ICommand;

namespace Inventory.Commands {
    /// <summary>
    /// The command to remove an item
    /// </summary>
    public class RemoveItemCommand : Interfaces_ICommand
    {
        private InventoryManager _inventoryManager; //Reference to the inventory manager
        private Item _item;                         //The item we are removing
        private int _quantity;                      //The quantity of the item we want to remove
        private int _slot;                          //The slot we want to remove the item from

        /// <summary>
        /// Constructor for the RemoveItemCommand
        /// </summary>
        /// <param name="inventoryManager">Reference to the inventory manage</param>
        /// <param name="item">The item we are removing</param>
        /// <param name="quantity">The quantity of the item we want to remove</param>
        /// <param name="slot">The slot we want to remove the item from</param>
        public RemoveItemCommand(InventoryManager inventoryManager, Item item, int quantity, int slot) {
            _inventoryManager = inventoryManager;
            _item = item;
            _quantity = quantity;
            _slot = slot;
        }

        /// <summary>
        /// Execute the command
        /// </summary>
        /// <returns></returns>
        public bool Execute()
        {
            return RemoveItemFromInventory(_item, _quantity, _slot);
        }
        
        /// <summary>
        /// Remove an item from inventory, Namely the alien battery
        /// </summary>
        /// <param name="item"></param>
        /// /// <param name="quantity">The quantity of the item we want to remove</param>
        /// <param name="index">The slot we want to remove the item from, if negative we are looking for first instance</param>
        private bool RemoveItemFromInventory(Item item, int quantity, int index) {
            // Get the inventory slots
            var inventorySlots = _inventoryManager.inventorySlots;
            
            // Get the inventory buttons
            var inventoryBtns = _inventoryManager.itemInventoryBtns;
            
            if(index >= 0) {
                // Remove from a specific slot
                SubtractFromSlot(inventorySlots,index, quantity);
                
                // Update the button's icon sprite and colour
                if (inventorySlots[index].stackSize <= 0) {
                    InventoryBtn.UpdateSprite(inventoryBtns[index].SpriteImage, null);
                    InventoryBtn.UpdateSpriteImageColour(inventoryBtns[index].SpriteImage, Color.clear);
                    InventoryBtn.UpdateSpriteImageColour(inventoryBtns[index].ButtonOutline, inventoryBtns[index].DefaultBtnColor);
                    InventoryBtn.UpdateQuantityText(inventoryBtns[index].QuantityText, "");
                }
                else {
                    InventoryBtn.UpdateQuantityText(inventoryBtns[index].QuantityText, inventorySlots[index].stackSize.ToString());
                }
                
            }
            else {
                // Search for the first instance of the item
                for (var i = 0; i < inventorySlots.Length; i++)
                {
                    if (inventorySlots[i].item == item)
                    {
                        // Remove as much as possible from this slot
                        var amountToRemove = Mathf.Min(quantity, inventorySlots[i].stackSize);
                        SubtractFromSlot(inventorySlots, i, amountToRemove);

                        // Reduce the quantity to remove by the amount removed
                        quantity -= amountToRemove;

                        // Stop if we've removed everything
                        if (quantity <= 0) {
                            // Update the button's icon sprite and colour
                            InventoryBtn.UpdateSprite(inventoryBtns[i].SpriteImage, null);
                            InventoryBtn.UpdateSpriteImageColour(inventoryBtns[i].SpriteImage, Color.clear);
                            InventoryBtn.UpdateSpriteImageColour(inventoryBtns[i].ButtonOutline, inventoryBtns[i].DefaultBtnColor);
                            InventoryBtn.UpdateQuantityText(inventoryBtns[i].QuantityText,"");
                            return true;
                        }
                    }
                }
            }
            return false;

        }

        /// <summary>
        /// Subtract from a slot's stack size
        /// </summary>
        /// <param name="inventorySlots">The inventory slots</param>
        /// <param name="slot">The slot</param>
        /// <param name="quantity">The amount to subtract</param>
        private void SubtractFromSlot(InventoryManager.InventorySlot[] inventorySlots,int slot, int quantity) {
            // Subtract from the stack size
            inventorySlots[slot].stackSize -= quantity;
            
            // If the stack size is now 0, remove the item
            if (inventorySlots[slot].stackSize <= 0) {
                inventorySlots[slot].item = null;
            }
            
            // Ensure the stack size is not negative
            if(inventorySlots[slot].stackSize < 0) {
                inventorySlots[slot].stackSize = 0;
            }
        }
    }
}
