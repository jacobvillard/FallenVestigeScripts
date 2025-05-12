using System.Collections;
using System.Collections.Generic;
using Managers;
using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// A script for breaking windows [Obsolete]
/// </summary>
public class BreakWindows : MonoBehaviour, IDamageable {

    /// <summary>
    /// The health of the window
    /// </summary>
    public float Health { get; set; }
    
    //The rigidbody of the window
    private Rigidbody rb;
    
    private void Start()
    {
        Health = 20;//Set the health of the window
        rb = GetComponent<Rigidbody>();//Get the rigidbody of the window
        rb.useGravity = false;//Set the gravity to false
        rb.isKinematic = true;//Set the kinematic to true
    }

    /// <summary>
    /// The function to damage the window
    /// </summary>
    /// <param name="damageAmount">damage to apply</param>
    /// <param name="hitPosition"></param>
    public void Damage(Health health, float damageAmount, Vector3 hitPosition)
    {
        //Apply the damage
        Health -= damageAmount;
        
        //If the health is less than 0
        if (Health <= 0) {
            rb.useGravity = true; //Set the gravity to true
            rb.isKinematic = false; //set the kinematic to false
            //AudioManager.Instance.Play(AudioManager.Instance.sounds[5]);//Play the window breaking sound
            AudioManager.Instance.PlaySoundByName("WoodBreak", 1, null);
            Destroy(gameObject, 120); //Destroy the window after 120 seconds
        }
    }
}

