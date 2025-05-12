using System.Collections;
using System.Collections.Generic;
using Inventory;
using Managers;
using Managers.Interfaces;
using Managers.Interfaces.Inventory;
using Managers.SingletonManagers;
using SaveSystem.NewSaveScripts;
using TMPro;
using UI;
using UnityEngine;

namespace Interactables {
    
    /// <summary>
    /// Attached to a game object in scene if it is interactive
    /// </summary>
    public class ItemInteraction : ObjectiveTriggerBase, IInteractable, IInventoryItem {
    
    
        /// <summary>
        /// A reference to the item data
        /// </summary>
        [Header("Item data")]
        public Item itemData;
    
        /// <summary>
        /// The quantity of the item
        /// </summary>
        [Header("Item Quantity")]
        [SerializeField] private int quantity = 1;

        /// <summary>
        /// Boolean to check if the item should be destroyed on pickup(If false, the item will be disabled)
        /// </summary>
        [Header("Item Interaction, Only turn on if you want to destroy the item on pickup")]
        [SerializeField] public bool destroyOnPickup;
        
        /// <summary>
        /// If the item has been picked up
        /// </summary>
        [SerializeField] public bool hasBeenPickup;
        
        
    
        [Header("Objective Handling")]
        [SerializeField] private bool handlingObjective; //If the item is handling an objective
        [SerializeField] private bool isMiniObjective; //If the item is a mini objective
        [SerializeField] private int objectiveIdentifier; //The objective identifier
        [SerializeField] private bool isNoneObjectiveWeapon; //If the item is a none objective weapon
    
    
    
        /// <summary>
        ///  Interact with the item
        /// </summary>
        public virtual void Interact() {
            var added = AddToInventory();
            
            //If the item was added to the inventory
            if (added) {
                hasBeenPickup = true;
                var animator = GameManager.Instance.armsAnimator;
                if (animator != null) animator.SetTrigger("PickUp"); //Play the pickup animation
                InventoryManager.Instance.sfxComponent.PlaySound(InventoryManager.Instance.sfxComponent.SoundAssets.GetRandomSoundWithRange(1,3)); //Play the item pickup sound
            }
            // If the inventory is full
            else {
                var txt = InventoryManager.Instance.inventoryFullTxt; //Get the inventory full text
                if(txt.gameObject.activeSelf) return; //If the text is already active, return
                InventoryManager.Instance.sfxComponent.PlaySound(InventoryManager.Instance.sfxComponent.SoundAssets.GetAudioClipByName("InventoryFull")); //Play the inventory full sound
                StartCoroutine(FadeOutCoroutine(InventoryManager.Instance.inventoryFullTxt, 2f)); //Fade out the text
                return;
            }
            
            //GameManager.Instance.DisplayNotification("Item Acquired", "You have Found " + transform.GetComponent<ItemComponent>().ItemData.itemName, transform.GetComponent<ItemComponent>().ItemData.spriteIcon); //Display the notification
            
            //Get the item spawner parent
            var ItemSpawnerParent = transform.GetComponentInParent<ItemSpawner>();
            if (ItemSpawnerParent != null)
            {
                ItemSpawnerParent.ItemPickedUp(gameObject);
            }
            
            //Objective handling
            if (handlingObjective)
            {
                //Debug.LogError("Shouldve called base");
                base.CompleteObjective(objectiveIdentifier, isMiniObjective);
                CompletionManager.Instance.OneTimeWeaponsList(objectiveIdentifier);
            }

            if (isNoneObjectiveWeapon)
            {
                CompletionManager.Instance.OneTimeWeaponsList(objectiveIdentifier);
            }

        
            //If the item should be destroyed on pickup
            if (destroyOnPickup) {
                Destroy(gameObject); //Destroy the game object
            }
            else {
                DisableMeshes(); //Disable the meshes
            }
            
            if(GameManager.Instance.inWatchUi)GameManager.Instance.player.GetComponent<WatchSystem>().CloseWatch();//Close the watch if it is open(NEEDS TO BE AT THE END)
        }

        /// <summary>
        /// Fades out the text over time
        /// </summary>
        /// <param name="textInstance">the text</param>
        /// <param name="duration">the duration</param>
        /// <returns> Duratiion + time displaying the txt</returns>
        private IEnumerator FadeOutCoroutine(TextMeshProUGUI textInstance, float duration) {
            // Set the text to be active
            textInstance.gameObject.SetActive(true);
            
            // yield return new WaitForSeconds(0.2f);
            yield return new WaitForSeconds(0.2f);
            
            // Get the current color of the text
            var originalColor = textInstance.color;

            // Calculate the fade-out rate
            var fadeRate = 1.0f / duration;
            var progress = 0.0f;

            // Gradually reduce the alpha over time
            while (progress < 1.0f) {
                progress += Time.deltaTime * fadeRate;
                textInstance.color = new Color(originalColor.r, originalColor.g, originalColor.b, Mathf.Lerp(originalColor.a, 0, progress));
                yield return null; 
            }

            // Set the alpha
            textInstance.color = new Color(originalColor.r, originalColor.g, originalColor.b, 0);

            // Deactivate
            textInstance.gameObject.SetActive(false);

            // Reset alpha
            textInstance.color = new Color(originalColor.r, originalColor.g, originalColor.b, 1.0f);
        }

        /// <summary>
        /// Add the item to the inventory
        /// </summary>
        /// <returns></returns>
        public bool AddToInventory() {
            return InventoryManager.Instance.AddItem(itemData, quantity, -1); //Add the item to the inventory
        }

        /// <summary>
        /// Disable the meshes
        /// </summary>
        public void DisableMeshes() {
            var meshRenderers = gameObject.GetComponentsInChildren<MeshRenderer>(); //Get all the mesh renderers
            foreach (var meshRenderer in meshRenderers) {
                meshRenderer.enabled = false; //Disable the mesh renderers
            }
            var colliders = gameObject.GetComponentsInChildren<Collider>(); //Get all the colliders
            foreach (var collider in colliders) {
                collider.enabled = false; //Disable the colliders
            }
            
            var lights = gameObject.GetComponentsInChildren<Light>(); //Get all the lights
            foreach (var lightComponent in lights) {
                lightComponent.enabled = false; //Disable the lights
            }
        }
    }
}
