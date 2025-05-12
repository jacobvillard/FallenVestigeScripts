using System;
using System.Collections;
using Managers;
using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Handles the interaction with the deadlock switch
/// </summary>
public class DeadlockSwitch : MonoBehaviour, IInteractable
{
    [SerializeField] private DeadlockDoor deadlockedDoor; // Reference to the deadlock door
    [SerializeField] private bool canInteract = true; // Flag to check if the switch can be interacted with
    private MeshRenderer _meshRenderer; // Reference to the mesh renderer
    private BoxCollider _collider; // Reference to the box collider
    
    
    /// <summary>
    /// Flag to check if the switch can be interacted with
    /// </summary>
    public bool CanInteract
    {
        get => canInteract;
        set => canInteract = value;
    }

    private void Start()
    {
        _meshRenderer = gameObject.GetComponent<MeshRenderer>(); //Get the mesh renderer
        _collider = gameObject.GetComponent<BoxCollider>(); //Get the box collider
        
        StartCoroutine(CheckOnDelay()); // Start the coroutine to check if the switch can be interacted with
    }

    /// <summary>
    /// Checks if the switch can be interacted with after a delay
    /// </summary>
    /// <returns></returns>
    private IEnumerator CheckOnDelay()
    {
        // Wait for a short delay before checking
        yield return new WaitForSeconds(0.1f);
        
        // Logic
        if (!canInteract)
        {
            deadlockedDoor.CurrentDeadlocks++; // Increment the deadlock amount
            deadlockedDoor.CheckDeadlockAmount(); // Check if the door can be opened
            // Temp until sound and anim are added
            _meshRenderer.enabled = false; // Hide the mesh renderer
            _collider.enabled = false; // Disable the collider
        }
    }

    /// <summary>
    /// Updates the deadlock amount, checks if the door can be opened, then destroys
    /// </summary>
    public void Interact()
    {
        // Check if the switch can be interacted with
        if (canInteract)
        {
            canInteract = false; // Set the switch to not be interactable
            deadlockedDoor.CurrentDeadlocks++; // Increment the deadlock amount
            deadlockedDoor.CheckDeadlockAmount(); // Check if the door can be opened
            // Temp until sound and anim are added
            _meshRenderer.enabled = false; // Hide the mesh renderer
            _collider.enabled = false; // Disable the collider
        }
    }
}
