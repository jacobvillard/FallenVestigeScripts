using UnityEngine.EventSystems;

namespace Inventory.Button {
    /// <summary>
    /// InventoryBackgroundBtn is a button that controls the background of each segment of the inventory
    /// </summary>
    public class InventoryBackgroundBtn : UnityEngine.UI.Button
    {
         /// <summary>
        /// When the pointer is up, check if the hold time is less than the threshold to determine behaviour
        /// </summary>
        /// <param name="eventData">Data about the pointer event</param>
        public override void OnPointerUp(PointerEventData eventData)
        {
            //Close the inventory
            InventoryManager.Instance.ToggleInventoryUI(false);
            
            // Update the isOverBgButton flag
            InventoryManager.Instance.IsOverBgButton = false;
        }
        
        /// <summary>
        /// When we enter the button
        /// </summary>
        /// <param name="eventData">Data about the pointer event</param>
        public override void OnPointerEnter(PointerEventData eventData)
        {
            // Call the base function
            base.OnPointerEnter(eventData);

            // Update the isOverBgButton flag
            InventoryManager.Instance.IsOverBgButton = true;
            
        
        }

        /// <summary>
        /// If the pointer exits the button
        /// </summary>
        /// <param name="eventData">Data about the pointer event</param>
        public override void OnPointerExit(PointerEventData eventData)
        {
            // Call the base function
            base.OnPointerExit(eventData);
            
            // Update the isOverBgButton flag
            InventoryManager.Instance.IsOverBgButton = false;
        }
    }
}
