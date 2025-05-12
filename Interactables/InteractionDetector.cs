using Inventory;
using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Handles the interaction detection for the player
/// </summary>
public class InteractionDetector : MonoBehaviour
{
    // TODO: [RenameVariables]
    /// <summary>
    /// Whether the player is in range of an interactable object
    /// </summary>
    public bool interactableInRange;
    
    /// <summary>
    /// The interaction distance
    /// </summary>
    public int interactDistance = 5;
    
    /// <summary>
    /// The array of colliders that are in range
    /// </summary>
    public Collider[] hits;
    
    /// <summary>
    /// The crosshair object
    /// </summary>
    public GameObject crosshair;
    
    private bool toggleCrosshair;

    /// <summary>
    /// Check if an interactable is in range, if so, show the crosshair, if not hide it
    /// </summary>
    private void Update() {
        CheckForInteractable();
        if(interactableInRange) {
            if (!crosshair.activeInHierarchy) {
                crosshair.SetActive(true);
                toggleCrosshair = true;
            }
        }
        else {
            if (toggleCrosshair && InventoryManager.Instance.CurrentEquippedItem == null) {
                crosshair.SetActive(false);
                toggleCrosshair = false;
            }
            else {
                toggleCrosshair = false;
            }
        }
    }
    
    /// <summary>
    /// Constantly checks for interactable objects
    /// </summary>
    private void CheckForInteractable()
    {
        hits = Physics.OverlapSphere(transform.position, interactDistance);
        
        for (var i = 0; i < hits.Length; i++)
        {
            var interactable = hits[i].GetComponent<IInteractable>();

            if (interactable != null)
            {
                interactableInRange = true;
                break; // found interactable
            }

            if (i == hits.Length - 1) 
            {
                interactableInRange = false; // no interactable found
            }
        }
    }
}
