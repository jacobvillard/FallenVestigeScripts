using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Inventory.Button {
    
    /// <summary>
    /// This script is for the inventory button to give it the custom behaviour
    /// </summary>
    public class InventoryBtn : UnityEngine.UI.Button
    {
        #region Properties

        // Variables for holding the button
        private bool _isHolding = false;
        private float _holdTime = 0.0f;

        /// <summary>
        /// Time required to detect a hold
        /// </summary>
        [SerializeField]private float holdThreshold = 0.3f;

        /// <summary>
        /// Default button colour
        /// </summary>
        public Color DefaultBtnColor;

        /// <summary>
        /// The text for the quantity of the item
        /// </summary>
        public TextMeshProUGUI QuantityText;


        /// <summary>
        /// The index of the button in the inventory
        /// </summary>
        public int Index;

        /// <summary>
        /// The sprite image of the button
        /// </summary>
        public Image SpriteImage;

        /// <summary>
        /// The outline of the button
        /// </summary>
        public Image ButtonOutline;
        
        #endregion


        protected override void Start() {
            // Get the quantity text
            QuantityText = GetComponentInChildren<TextMeshProUGUI>();
            
            // Call the base start function
            base.Start();
        }


        /// <summary>
        /// Update the sprite image of the button 
        /// </summary>
        /// <param name="image">The image to update</param>
        /// <param name="sprite">The sprite to update to</param>
        public static void UpdateSprite(Image image, Sprite sprite) {
            image.sprite = sprite;
        }

        /// <summary>
        /// Update the sprite image of the button with a new colour
        /// </summary>
        /// <param name="image">The image to update</param>
        /// <param name="colour">The colour to update to</param>
        public static void UpdateSpriteImageColour(Image image, Color colour) {
            image.color = colour;
        }


        /// <summary>
        /// Update the quantity text of the button
        /// </summary>
        /// <param name="textMeshProUGUI">The text we want to edit</param>
        /// <param name="text">The quantity to update to </param>
        public static void UpdateQuantityText(TextMeshProUGUI textMeshProUGUI, string text) {
            if(text is "0" or "1" or "") {
                textMeshProUGUI.text = "";
                return;
            }
            
            textMeshProUGUI.text = text;
        }


        /// <summary>
        /// This function exists to suppress the default button behavior
        /// </summary>
        /// <param name="eventData">Data about the pointer event</param>
        public override void OnPointerClick(PointerEventData eventData)
        {
            // Do nothing
        }
        
        /// <summary>
        /// Called when the pointer is down
        /// </summary>
        /// <param name="eventData">Data about the pointer event</param>
        public override void OnPointerDown(PointerEventData eventData)
        {
            _isHolding = true; //Start holding
            _holdTime = 0.0f;  //Reset the hold time
            
            //Start the coroutine to increment the hold time
            StartCoroutine(HoldCheckCoroutine());
            
            // If is left click update the index
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                InventoryManager.Instance.StartedDragFromIndex = Index;
                InventoryManager.Instance.IsDraggingItem = true; // Set the dragging flag
            }
        }

        /// <summary>
        /// When the pointer is up, check if the hold time is less than the threshold to determine behaviour
        /// </summary>
        /// <param name="eventData">Data about the pointer event</param>
        public override void OnPointerUp(PointerEventData eventData)
        {
            // If the button is right-clicked, drop the item
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                InventoryManager.Instance.DropItem(Index);
            }
            // If the button is left-clicked, select the item or move it
            else 
            {
                // If the button is still being held and the hold time is less than the threshold, invoke the onClick event
                if (_isHolding && _holdTime < holdThreshold)
                {
                    // Invoke the onClick event (this will call the function assigned to the button in the inspector)
                    onClick.Invoke();
                    InventoryManager.Instance.SelectItem(Index, true);
                }
                // Behaviour for moving the item
                else
                {
                    // move the item if the drag started from the same index and the is over index is not the same as the started index
                    if(InventoryManager.Instance.StartedDragFromIndex == Index && 
                       InventoryManager.Instance.IsOverIndex != Index && 
                       InventoryManager.Instance.IsOverIndex != -1)
                    {
                        InventoryManager.Instance.MoveItem(Index, InventoryManager.Instance.IsOverIndex);
                    }
                    
                    // Drop the item if the drag started from the same index and the is over bg button
                    if (InventoryManager.Instance.StartedDragFromIndex == Index &&
                        InventoryManager.Instance.IsOverIndex == -1) {
                        InventoryManager.Instance.DropItem(Index);
                    }
                }
            }

          
            InventoryManager.Instance.StartedDragFromIndex = -1;// Reset the drag index
            InventoryManager.Instance.IsDraggingItem = false; // Reset the dragging flag
            _isHolding = false; // Reset the holding flag
        }
        
        /// <summary>
        /// When we enter the buttn
        /// </summary>
        /// <param name="eventData">Data about the pointer event</param>
        public override void OnPointerEnter(PointerEventData eventData)
        {
            // Call the base function
            base.OnPointerEnter(eventData);

            // Update the is over index
            if (InventoryManager.Instance.StartedDragFromIndex != -1)
            {
                InventoryManager.Instance.IsOverIndex = Index;
            }
            
            //Update the tooltip with the item damage, cooldown and firerate
            if(InventoryManager.Instance.inventorySlots[Index].item != null)
            {
                // Update the tooltip with the item name and description
                var str = "<b><size=45>" + InventoryManager.Instance.inventorySlots[Index].item.itemName + "</size></b>" 
                          + "\n" + "<i>" + InventoryManager.Instance.inventorySlots[Index].item.description + "</i>";
               
                // Damage
                if (InventoryManager.Instance.inventorySlots[Index].item.damage > 0)
                {

                    var totalSegments = 10; // The total number of segments in the bar
                    var filledSegments = (int) Mathf.Ceil(InventoryManager.Instance.inventorySlots[Index].item.damage / 10); 
                    var progressBar = new string('█', filledSegments) + new string('░', totalSegments - filledSegments);
                    str += "\n" + "<b><size=20>" + "Damage:" + (int) Mathf.Ceil(InventoryManager.Instance.inventorySlots[Index].item.damage) + "\n"  + progressBar + "</size></b>" ;
                    
                }
                // Cooldown
                if(InventoryManager.Instance.inventorySlots[Index].item.attackCooldown > 0)
                {
                    var totalSegments = 10; // The total number of segments in the bar
                    var filledSegments = (int) Mathf.Ceil(InventoryManager.Instance.inventorySlots[Index].item.attackCooldown / 5); 
                    var progressBar = new string('█', totalSegments - filledSegments) + new string('░',  filledSegments);
                    str += "\n" + "<b><size=20>" + "Cooldown:" + (int) Mathf.Ceil(InventoryManager.Instance.inventorySlots[Index].item.attackCooldown )+"s" + "\n" +  progressBar+ "</size></b>" ;
                }
                // Firerate
                if(InventoryManager.Instance.inventorySlots[Index].item.fireRate > 0)
                {
                    var totalSegments = 10; // The total number of segments in the bar
                    var filledSegments = (int) Mathf.Ceil(InventoryManager.Instance.inventorySlots[Index].item.fireRate / 100); 
                    var progressBar = new string('█', filledSegments) + new string('░', totalSegments - filledSegments);
                    str += "\n" + "<b><size=20>" + "Firerate:" +  (int) Mathf.Ceil(InventoryManager.Instance.inventorySlots[Index].item.fireRate) + "\n"  + progressBar + "</size></b>" ;
                }
                
                // Update the tooltip with the sring
                InventoryManager.Instance.UpdateTooltip(str);
            }
            
        
        }

        /// <summary>
        /// If the pointer exits the button, stop holding
        /// </summary>
        /// <param name="eventData">Data about the pointer event</param>
        public override void OnPointerExit(PointerEventData eventData)
        {
            // Call the base function
            base.OnPointerExit(eventData);
            
            // Reset the is over index
            if (InventoryManager.Instance.StartedDragFromIndex != -1)
            {
                InventoryManager.Instance.IsOverIndex = -1;
            }
            
            // Reset the tooltip
            InventoryManager.Instance.UpdateTooltip("");
            
            // Reset the holding flag
            _isHolding = false;
        }
        
        /// <summary>
        /// This coroutine will increment the hold time while the button is being held
        /// </summary>
        /// <returns></returns>
        private IEnumerator HoldCheckCoroutine()
        {
            // While the button is being held, increment the hold time
            while (_isHolding)
            {
                _holdTime += Time.deltaTime; // Increment the hold time
                yield return null; // Wait for the next frame
            }
        }


 
        
    }
}
