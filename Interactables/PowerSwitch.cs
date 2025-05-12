using System.Collections.Generic;
using Managers.Interfaces;
using UnityEngine;

public class PowerSwitch : MonoBehaviour, IInteractable
{
    // TODO: [RenameVariables]
    [SerializeField] private GameObject GreenLightObject;
    [SerializeField] private GameObject RedightObject;
    [SerializeField] private List<GameObject> GameLights;
    
    /// <summary>
    /// Has the player interacted with the switch?
    /// </summary>
    public bool hasInteracted;
    
    /// <summary>
    /// On player interaction with the switch, turn on the green light and turn off the red light and play the
    /// animation.
    /// </summary>
    public void Interact()
    {
        if (hasInteracted)
        {
            return;
        }
        
        GreenLightObject.SetActive(true);
        RedightObject.SetActive(false);
        this.enabled = false;  
        GameLights.ForEach(lightObj => lightObj.SetActive(true));
      
        // Grab the animation component and play the animation
        gameObject.GetComponent<Animation>().Play();
        hasInteracted = true;
    }
}
