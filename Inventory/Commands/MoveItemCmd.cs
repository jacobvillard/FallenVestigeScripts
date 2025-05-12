using Inventory.Button;
using Interfaces_ICommand = Managers.Interfaces.ICommand;
using UnityEngine;
namespace Inventory.Commands {
    
    
    /// <summary>
    /// Move item command
    /// </summary>
    public class MoveItemCmd : Interfaces_ICommand
    {
        private InventoryManager _inventoryManager; //Reference to the inventory manager
        private int _oldIndex; //The index of the item we want to move
        private int _newIndex; //The index of where we want to move the item to


        /// <summary>
        /// Constructor for the SelectItemCommand
        /// </summary>
        /// <param name="inventoryManager">Reference to the inventory manager</param>
        /// <param name="oldIndex">The index of the item we want to move</param>
        /// <param name="newIndex">The index of where we want to move the item to</param>
        public MoveItemCmd(InventoryManager inventoryManager, int oldIndex, int newIndex) 
        {
            _inventoryManager = inventoryManager;
            _oldIndex = oldIndex;
            _newIndex = newIndex;
        }

        /// <summary>
        /// Execute the command
        /// </summary>
        /// <returns></returns>
        public bool Execute()
        {
            MoveItem(_oldIndex, _newIndex);
            return true;
        }

        private void MoveItem(int oldIndex, int newIndex) 
        {
            // Get the inventory slots
            var inventorySlots = _inventoryManager.inventorySlots;
            var inventoryBtns = _inventoryManager.itemInventoryBtns;
            
            // Get temp item and stack size
            var tempItem = inventorySlots[newIndex].item;
            var tempStackSize = inventorySlots[newIndex].stackSize;
            
            // Swap the items
            inventorySlots[newIndex].item = inventorySlots[oldIndex].item;
            inventorySlots[newIndex].stackSize = inventorySlots[oldIndex].stackSize;
            inventorySlots[oldIndex].item = tempItem;
            inventorySlots[oldIndex].stackSize = tempStackSize;
            
            // Update the button values for new index
            if (inventorySlots[newIndex].item != null) 
            {
                InventoryBtn.UpdateSprite(inventoryBtns[newIndex].SpriteImage, inventorySlots[newIndex].item.spriteIcon);
                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[newIndex].SpriteImage, Color.white);
                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[newIndex].ButtonOutline, inventorySlots[newIndex].item.btnColor);
                InventoryBtn.UpdateQuantityText(inventoryBtns[newIndex].QuantityText, inventorySlots[newIndex].stackSize.ToString());
                
            }
            else 
            {
                InventoryBtn.UpdateSprite(inventoryBtns[newIndex].SpriteImage, null);
                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[newIndex].SpriteImage, Color.clear);
                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[newIndex].ButtonOutline, inventoryBtns[newIndex].DefaultBtnColor);
                InventoryBtn.UpdateQuantityText(inventoryBtns[newIndex].QuantityText,"");
            }
            
            // Update the button values for old index
            if (inventorySlots[oldIndex].item != null) 
            {
                InventoryBtn.UpdateSprite(inventoryBtns[oldIndex].SpriteImage, inventorySlots[oldIndex].item.spriteIcon);
                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[oldIndex].SpriteImage, Color.white);
                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[oldIndex].ButtonOutline, inventorySlots[oldIndex].item.btnColor);
                InventoryBtn.UpdateQuantityText(inventoryBtns[oldIndex].QuantityText, inventorySlots[oldIndex].stackSize.ToString());
            }
            else 
            {
                InventoryBtn.UpdateSprite(inventoryBtns[oldIndex].SpriteImage, null);
                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[oldIndex].SpriteImage, Color.clear);
                InventoryBtn.UpdateSpriteImageColour(inventoryBtns[oldIndex].ButtonOutline, inventoryBtns[oldIndex].DefaultBtnColor);
                InventoryBtn.UpdateQuantityText(inventoryBtns[oldIndex].QuantityText,"");
            }

   
        }

    }
}
