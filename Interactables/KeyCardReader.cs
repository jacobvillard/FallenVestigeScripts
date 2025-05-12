using System.Collections;
using Inventory;
using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Manages the keycard and the door unlocking system
/// </summary>
public class KeyCardReader : MonoBehaviour, IInteractable
{
    // TODO: [RenameVariables]
    [SerializeField] private Item Keycode;
    [SerializeField] private GameObject door;
    [SerializeField] private bool isOpen;
    private bool _canInteract = true;
    
    /// <summary>
    /// Is the keycard reader open?
    /// </summary>
    public bool IsOpen
    {
        get => isOpen;
        set => isOpen = value;
    }

    /// <summary>
    /// Checks if the keycard reader is open
    /// </summary>
    private void Start()
    {
        StartCoroutine(CheckOnDelay());
    }

    /// <summary>
    /// Checks if the keycard reader is open and if so, plays the animation
    /// </summary>
    /// <returns>Enumerator that waits 0.1f before continuing</returns>
    private IEnumerator CheckOnDelay()
    {
        yield return new WaitForSeconds(0.1f);
        if (isOpen)
        {
            _canInteract = false;
            PlayAnim();
        }
    }

    /// <summary>
    /// On interaction check if the player has the keycard in thier invetory and opens the door
    /// </summary>
    public void Interact()
    {
        if (!_canInteract)
        {
            return;
        }
        
        // To avoid errors this changes back to the inventory later
        if (InventoryManager.Instance.CheckForItem(Keycode))
        {
            // Holster the held item incase we are holding the keycard and then remove it from the inventory
            InventoryManager.Instance.HolsterItem(Keycode);
            InventoryManager.Instance.RemoveItem(Keycode, 1, -1);
            PlayAnim();
            _canInteract = false;
            isOpen = true;
        }
    }

    /// <summary>
    /// Plays the animation
    /// </summary>
    private void PlayAnim()
    {
        // Grab the animation component
        Animation doorAnimator = door.GetComponent<Animation>();
        doorAnimator.Play();
    }
}
