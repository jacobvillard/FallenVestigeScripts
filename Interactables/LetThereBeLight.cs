using System.Collections;
using Managers.Interfaces;
using SaveSystem.NewSaveScripts;
using UnityEngine;

/// <summary>
/// Turns on the lights when interacted with
/// </summary>
public class LetThereBeLight : MonoBehaviour, IInteractable
{
    // TODO: Put lights in a list
    
    /// <summary>
    /// The first light object
    /// </summary>
    public Light light1;
    
    /// <summary>
    /// The second light object
    /// </summary>
    public Light light2;
    
    /// <summary>
    /// The third light object
    /// </summary>
    public Light light3;
    
    /// <summary>
    /// The audio source of the object
    /// </summary>
    public AudioSource audioSource;
    
    /// <summary>
    /// The sound to play when the lights are turned on
    /// </summary>
    public AudioClip audioClip;
    
    /// <summary>
    /// Flag that indicates if the lights have been turned on
    /// </summary>
    public bool hasBeenInteracted;

    private GenericSaveComponent _genericSaveComponent;

    // TODO: [RenameMethod]
    /// <summary>
    /// Turns on the lights and sets the hasBeenInteracted flag to true
    /// </summary>
    public void turnOnLightsSaved()
    {
        hasBeenInteracted = true;
        light1.enabled = true;
        light2.enabled = true;
        light3.enabled = true;
        Destroy(this);
    }

    /// <summary>
    /// On interaction, check if the lights have already been turned on. If not, play the sound and turn on the lights.
    /// </summary>
    public void Interact()
    {
        if (hasBeenInteracted) return;
        
        // Grab the generic save component
        _genericSaveComponent = GetComponent<GenericSaveComponent>();
        _genericSaveComponent.tripped = true;
        
        // Play the sound and turn on the lights
        audioSource.PlayOneShot(audioClip);
        StartCoroutine(TurnOnLights());
    }

    /// <summary>
    /// Turns on the lights one by one
    /// </summary>
    /// <returns>Enumerator that waits 1f before continuing</returns>
    private IEnumerator TurnOnLights() {
        hasBeenInteracted = true;
        light1.enabled = true;
        yield return new WaitForSeconds(1f);
        light2.enabled = true;
        yield return new WaitForSeconds(1f);
        light3.enabled = true;
        Destroy(this);
    }
}

