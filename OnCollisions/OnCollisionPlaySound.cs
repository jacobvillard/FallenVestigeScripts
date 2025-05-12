using System.Collections;
using System.Collections.Generic;
using Managers;
using UnityEngine;
/// <summary>
/// Plays a sound when the player enters the collider
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class OnCollisionPlaySound : MonoBehaviour
{

    /// <summary>
    /// On start, set the collider to be a trigger
    /// </summary>
    private void Start()
    {
        // Set the collider to be a trigger
        GetComponent<BoxCollider>().isTrigger = true;
    }

    /// <summary>
    /// Handles the player entering the collider.
    /// </summary>
    /// <param name="other">The gameobject that is collided with</param>
    private void OnTriggerEnter(Collider other)
    {
        // We collide with the player
        if (other.gameObject.layer == 6)
        {
            
            AudioManager.Instance.PlaySoundByName("Bush", 2,null);
            

        }
    }
}
