using System.Collections;
using System.Collections.Generic;
using Managers;
using UnityEngine;


/// <summary>
/// Sets the swim state for player when triggered
/// </summary>
public class SwimCollider : MonoBehaviour {
    
    /// <summary>
    /// Lose stamina when swimming bool
    /// </summary>
    [SerializeField] private bool loseStamina = true;
    
    /// <summary>
    /// On trigger enter, set the swim state for the player
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other) {
        //If the player enters the collider, they swim
        if (other.transform.CompareTag("Player")) {
            var playerController = other.transform.GetComponent<Player.Player>();
            playerController.SetSwimState(true, transform.position.y, loseStamina);
            //AudioManager.Instance.Play(AudioManager.Instance.sounds[6]);
            AudioManager.Instance.PlaySoundByName("Splash", 1, null);
        }
    }

    /// <summary>
    /// On trigger exit, set the swim state for the player
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other) {
        //If the player exits the collider, they stop swimming
        if (other.transform.CompareTag("Player")) {
            var playerController = other.transform.GetComponent<Player.Player>();
            playerController.SetSwimState(false, 0, loseStamina);
        }
    }
}

