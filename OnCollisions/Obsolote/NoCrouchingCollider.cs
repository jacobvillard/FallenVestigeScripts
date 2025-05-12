using System.Collections;
using System.Collections.Generic;
using Managers;
using Managers.SingletonManagers;
using UnityEngine;

/// <summary>
/// Prevents the player from crouching when they enter the collider [Obsolete]
/// </summary>
public class NoCrouchingCollider : MonoBehaviour
{

    /// <summary>
    /// On trigger enter, if the player enters the collider, they can't crouch
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        //if the player enters the collider, they can't crouch
        if (other.gameObject.layer == 6 )
        {
            //If the player is crouched, uncrouch them
            if (GameManager.Instance.player.GetComponent<Player.Player>().IsCrouched) 
            {
                // TODO: Add this functionality back in
                //GameManager.Instance.player.GetComponent<PlayerController>().UnCrouch();
            }
            GameManager.Instance.player.GetComponent<Player.Player>().CanCrouch = false;
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        //if the player exits the collider, they can crouch again
        if (other.gameObject.layer == 6 ) 
        {
            GameManager.Instance.player.GetComponent<Player.Player>().CanCrouch = true;
        }
    }
}
