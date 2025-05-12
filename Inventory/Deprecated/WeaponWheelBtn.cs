using UnityEngine;

// namespace Inventory
namespace Inventory.Deprecated {
    
    /// <summary>
    /// Logic for a weapon wheel button
    /// </summary>
    public class WeaponWheelBtn : MonoBehaviour {
        
        /// <summary>
        /// Reference to the item that the button represents
        /// </summary>
        public Item item;
        
        //The button component
        //private Button _button;

        private void Start() {
            //_button = GetComponent<Button>();


        }

        /// <summary>
        /// Logic for when button is pressed
        /// </summary>
        public void OnButtonClick() {
            //If the player has the item in their inventory, equip it
            //if (InventoryManager.Instance.CheckIfItemInInventory(item)) {
            //    InventoryManager.Instance.EquipItem(item);
            //}
        }
    }
}
