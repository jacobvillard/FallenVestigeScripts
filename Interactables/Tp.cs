using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CharacterController = UnityEngine.CharacterController;

/// <summary>
/// Teleports the player to a new location [Obsolete]
/// </summary>
public class Tp : MonoBehaviour {

    [Header("Location to teleport to")]
    [SerializeField] private Transform location; //The location to teleport to

    /// <summary>
    /// Teleports the player to the new location when they enter the trigger
    /// </summary>
    /// <param name="other">The collider that entered the trigger</param>
    private void OnTriggerEnter(Collider other) {
        
        //If the collider is the player
        if (other.transform.CompareTag("Player")) {
            //Get the character controller
            var controller = other.GetComponent<CharacterController>();
        
            //If the controller is not null
            if (controller != null) {
                
                //Disable the controller
                controller.enabled = false;
                
                //Set the player's position to the location
                other.transform.position = location.position;
                
                //Enable the controller
                controller.enabled = true;
            }
        }
    }


}
