using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class allows us to push a player whilst they are swimming
/// </summary>
public class SwimCurrent : MonoBehaviour {
    
    /// <summary>
    /// Force strength of the current
    /// </summary>
    public float forceStrength = 1f;
    
    /// <summary>
    /// Flag to determine if the current is tripped
    /// </summary>
    public bool trippedCurrent;
    
    //Reference to the player's CharacterController
    private CharacterController _playerController;
    /// <summary>
    /// Get the player controller on trigger enter
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) {
            _playerController = other.GetComponent<CharacterController>();
        }
    }

    /// <summary>
    /// On trigger stay applies a force to the player
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerStay(Collider other)
    {
        if (_playerController != null && other.CompareTag("Player"))
        {
            Vector3 force;
            if(trippedCurrent)
            {
                force = new Vector3(forceStrength, 0, 0); 
            }
            else
            {
                force = new Vector3(-forceStrength, 0, 0);
            }

            _playerController.Move(force * Time.deltaTime);    
        }
    }

    /// <summary>
    /// When the player leaves the trigger, clear the reference to the CharacterController
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other)
    {
        // Check if the object leaving the trigger is the player
        if (other.CompareTag("Player"))
        {
            // Clear the reference to the player's CharacterController
            _playerController = null;
        }
    }
}
