using Inventory.Button;
using UnityEngine;
using Interfaces_ICommand = Managers.Interfaces.ICommand;

namespace Inventory.Commands {
    /// <summary>
    /// The command to add an item
    /// </summary>
    public class AddItemCommand : Interfaces_ICommand
    {
        private InventoryManager _inventoryManager; //Reference to the inventory manager
        private Item _item; //The item we are adding
        private int _quantity; //The quantity of the item we want to add
        private int _currentIndex; //The current index of the item in the inventory that we are added
        private int _index; //The current index of the item in the inventory that we are added
   

        /// <summary>
        /// The constructor for the AddItemCommand
        /// </summary>
        /// <param name="inventoryManager">Reference to the inventory manager</param>
        /// <param name="item">The item we are adding</param>
        /// <param name="quantity">The quantity of the item we want to add</param>
        public AddItemCommand(InventoryManager inventoryManager, Item item, int quantity, int index) {
            _inventoryManager = inventoryManager;
            _item = item;
            _quantity = quantity;
            _index = index;
        }
        
        /// <summary>
        /// Execute the command
        /// </summary>
        /// <returns>Returns the success of adding the item(s)</returns>
        public bool Execute()
        {
            // Add the item to the inventory
            return AddItemToInventory(_item, _quantity, _index);
        }

        /// <summary>
        /// Add item to inventory
        /// </summary>
        /// <param name="item">The item we are adding</param>
        /// <param name="quantity">The quantity of the item we want to add</param>
        /// <returns>Return if we successfully added the item</returns>>
        private bool AddItemToInventory(Item item, int quantity , int index) {
            // Get the inventory slots
            var inventorySlots = _inventoryManager.inventorySlots;
            
            var inventoryBtns = _inventoryManager.itemInventoryBtns;

            if (index < 0) {
                // Only look for an existing stack if the item can stack
                if (item.maxStackSize > 1) {
                    // For loop to find an existing stack to add to
                    for (var i = 0; i < inventorySlots.Length; i++) {
                        // Check if the item is the same and the stack is not full
                        if (inventorySlots[i].item == item && inventorySlots[i].stackSize < item.maxStackSize) {
                            // Add to an existing stack
                            var spaceLeft = item.maxStackSize - inventorySlots[i].stackSize;
                            var amountToAdd = Mathf.Min(spaceLeft, quantity);
                        
                            // Update the button values
                            var q = AddItem(inventorySlots, i, inventorySlots[i].stackSize + amountToAdd, quantity, amountToAdd);
                            if (q <= 0) {
                                // Update the buttons icon sprite
                                InventoryBtn.UpdateSprite(inventoryBtns[i].SpriteImage, inventorySlots[i].item.spriteIcon);
                                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[i].SpriteImage, Color.white);
                                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[i].ButtonOutline, inventorySlots[i].item.btnColor);
                                InventoryBtn.UpdateQuantityText(inventoryBtns[i].QuantityText,inventorySlots[i].stackSize.ToString());
                                return true;// All items added
                            }
                        }
                    }
                }
                
                // For loop to find an empty slot to add to if no stack was found
                for (var i = 0; i < inventorySlots.Length; i++) {
                    // Check if the slot is empty
                    if (inventorySlots[i].item == null) {
                        // Empty slot found, add the item here
                        inventorySlots[i].item = item;
                        inventorySlots[i].stackSize = Mathf.Min(quantity, item.maxStackSize);

                        // Update the button values
                        var q = AddItem(inventorySlots, i, inventorySlots[i].stackSize, quantity, inventorySlots[i].stackSize);
                        if (q <= 0) {
                            // Update the buttons icon sprite
                            InventoryBtn.UpdateSprite(inventoryBtns[i].SpriteImage, inventorySlots[i].item.spriteIcon);
                            InventoryBtn.UpdateSpriteImageColour(inventoryBtns[i].SpriteImage, Color.white);
                            InventoryBtn.UpdateSpriteImageColour(inventoryBtns[i].ButtonOutline, inventorySlots[i].item.btnColor);
                            InventoryBtn.UpdateQuantityText(inventoryBtns[i].QuantityText,inventorySlots[i].stackSize.ToString());
                            return true;// All items added
                        }
                    }
                }
            }
            // If we are adding to a specific index
            else {
                inventorySlots[index].item = item; // Set the item in the slot
                inventorySlots[index].stackSize = Mathf.Min(quantity, item.maxStackSize); // Set the stack size
                
                // Update the button values
                InventoryBtn.UpdateSprite(inventoryBtns[index].SpriteImage, inventorySlots[index].item.spriteIcon);
                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[index].SpriteImage, Color.white);
                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[index].ButtonOutline, inventorySlots[index].item.btnColor);
                InventoryBtn.UpdateQuantityText(inventoryBtns[index].QuantityText,inventorySlots[index].stackSize.ToString());
            }

            // If we reach this point, the inventory is full
            Debug.Log($"Inventory is full. Could not add {quantity} of {item.name}.");
            return false;
        }
        
        /// <summary>
        /// Add item to the inventory slot, reduces code duplication
        /// </summary>
        /// <param name="inventorySlots">The slots</param>
        /// <param name="index">Index of for loop</param>
        /// <param name="newStackSize">New stack size</param>
        /// <param name="quantity">Current quantity</param>
        /// <param name="amountToAdd">Amount to add to quantity</param>
        /// <returns></returns>
        private int AddItem(InventoryManager.InventorySlot[] inventorySlots, int index, int newStackSize, int quantity, int amountToAdd) {
            inventorySlots[index].stackSize = newStackSize; // Update the stack size
            quantity -= amountToAdd;                        // Reduce the quantity to add
            _currentIndex = index;                          // Set the current index
            return quantity;                                // Return the remaining quantity
        
        
        }

    }
    
    
}
