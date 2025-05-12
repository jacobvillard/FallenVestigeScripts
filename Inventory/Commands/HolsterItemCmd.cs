using Managers;
using UnityEngine;
using Interfaces_ICommand = Managers.Interfaces.ICommand;

namespace Inventory.Commands {
    
    /// <summary>
    /// Command to holster an item
    /// </summary>
    public class HolsterItemCmd : Interfaces_ICommand
    {
        private InventoryManager _inventoryManager; //Reference to the inventory manager
        private bool _nullifyCurrentEquipped; //Bool to nullify the current equipped item

        /// <summary>
        /// Constructor for the RemoveItemCommand
        /// </summary>
        /// <param name="inventoryManager">Reference to the inventory manage</param>
        /// <param name="nullifyCurrentEquipped">Bool to nullify the current equipped item</param>
        public HolsterItemCmd(InventoryManager inventoryManager, bool nullifyCurrentEquipped) {
            _inventoryManager = inventoryManager;
            _nullifyCurrentEquipped = nullifyCurrentEquipped;
        }

        /// <summary>
        /// Execute the command
        /// </summary>
        /// <returns></returns>
        public bool Execute() {
            HolsterItem(_nullifyCurrentEquipped);
            return true;
        }
        
        /// <summary>
        /// Holsters the game object of an item, this will remove the parent and set active to false
        /// </summary>
        /// <param name="nullifyCurrentEquipped">This bool dictates if we should nullify current equipped item</param>
        private void HolsterItem( bool nullifyCurrentEquipped) {
            // Get the current equipped item
            var currentEquippedItem = _inventoryManager.CurrentEquippedItem;
            
            // If the current equipped item is null return
            if(currentEquippedItem == null)return;
            
            //Set to active false and remove parent
            currentEquippedItem.SetActive(false);
            currentEquippedItem.transform.SetParent(null);
            
            //Nullify
             _inventoryManager.CurrentEquippedItem = null;

            //Turn off crosshair
            _inventoryManager.Crosshair.SetActive(false);
        }
    }
}
