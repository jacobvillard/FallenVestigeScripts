using System.Collections;
using System.Collections.Generic;
using Interactables;
using Inventory;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using TMPro;
using UnityEngine;

public class InteractionRay : MonoBehaviour, IRefreshKeybindings {
    /// <summary>
    /// The interaction distance of the ray
    /// </summary>
    public float interactDistance = 3f;
    
    // Reference to TextMeshPro HUD element for displaying item names
    public TextMeshProUGUI interactionText;

    // Variable to store the current interactable item
    private IInteractable currentInteractable;
    
    // Interaction Key binds
    [Header("Interaction Key binds")]
    [SerializeField] private InputSO inputSo;
    
    /// <summary>
    /// Key to interact with objects
    /// </summary>
    public KeyCode interactKey = KeyCode.E;
    
    /// <summary>
    /// Key to holster items
    /// </summary>
    public KeyCode holsterKey = KeyCode.G;
    
    private void Start() {
        RefreshKeybindings();
    }
    
    /// <summary>
    /// Refresh the keybindings
    /// </summary>
    public void RefreshKeybindings() {
        interactKey = inputSo.GetKeyForAction("interactKey", interactKey);
        holsterKey = inputSo.GetKeyForAction("holsterKey", holsterKey);
    }


    /// <summary>
    /// Update is called once per frame and checks for interactable objects and handles input
    /// </summary>
    private void Update() {
        CheckForInteractable();
        
        if (Input.GetKeyDown(interactKey))
            AttemptInteraction();
        if (Input.GetKeyDown(holsterKey)) {
            AttemptHolster();
        }
            
     
    }

    /// <summary>
    /// Constantly checks for interactable objects
    /// </summary>
    private void CheckForInteractable()
    {
        //Raycast to check for interactable objects
      
        var ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out var hit, interactDistance)) {
            //Check if the object hit by the ray is interactable
            var interactable = hit.collider.GetComponent<IInteractable>();
            
            if (interactable != null ) {
                //Set the current interactable object
                currentInteractable = interactable;
                
                //Set the interaction text
                var item = hit.collider.GetComponent<ItemInteraction>();
                if (item != null) {
                        interactionText.text = "Press " + interactKey + " to interact with " + item.itemData.itemName;
                } else {
                    interactionText.text = "Press " + interactKey + " to interact with " + hit.collider.gameObject.name;
                }
                interactionText.gameObject.SetActive(true); // Show the interaction text
            } else {
                //Clear the interaction text if the ray hits a non-interactable object
                ClearInteractionText();
            }
        } else {
            //Clear the interaction text if the ray hits nothing
            ClearInteractionText();
        }
    }
    
    /// <summary>
    /// Clears the interaction text from the HUD
    /// </summary>
    private void ClearInteractionText() {
        currentInteractable = null;
        interactionText.gameObject.SetActive(false);
        interactionText.text = "";
    }

    /// <summary>
    /// Try to pick up an item
    /// </summary>
    private void AttemptInteraction() {
        if(GameManager.Instance.gameIsPaused || GameManager.Instance.inWatchUi || GameManager.Instance.inFullscreenWatchUi  || GameManager.Instance.inDeathScreenUI || GameManager.Instance.inInventoryWheel) return;
        if (currentInteractable != null) {
            currentInteractable.Interact();
        }
    }
    
    /// <summary>
    /// Try to holster an item
    /// </summary>
    private void AttemptHolster() {
        //Toggle between holstered and unholstered
        if (!InventoryManager.Instance.HolsterEnabled) {
            InventoryManager.Instance.HolsterItem(false);
        } 
        else {
            InventoryManager.Instance.UnHolsterItem();
        }


    }

    
}
