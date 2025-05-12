using System;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// DuckThrowable is a script that handles the throwing of a duck object.
/// </summary>
public class DuckThrowable : MonoBehaviour
{
    private Rigidbody _rb; //Reference to the Rigidbody component
    private AudioSource _audioSource; //Reference to the AudioSource component
    [SerializeField] private AudioClip audioClip; //Audio clip to play on collision
    [SerializeField] private float throwForce = 20f; //Force applied to the duck when thrown
    [SerializeField]private float damage = 1f; //Damage dealt to the target on collision
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody>(); //Rigidbody component is assigned to the _rb variable
        _audioSource = GetComponent<AudioSource>(); //AudioSource component is assigned to the _audioSource variable
        
        //If the Rigidbody component is not null
        if (_rb != null)
        {
            //Get the direction of the camera and normalize it
            var ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2.03f, Screen.height / 2f));
            
            //Calculate the direction of the throw
            var direction = ray.direction.normalized;
            
            //Calculate the combined force to be applied to the duck
            var combinedForce = direction * throwForce + Vector3.up * 5f;
            
            //Apply the force to the Rigidbody component
            _rb.AddForce(combinedForce, ForceMode.Impulse);
        }
    }

    /// <summary>
    /// OnCollisionEnter is called when the duck collides with another object.
    /// </summary>
    /// <param name="other">The objecy collided with</param>
    public void OnCollisionEnter(Collision other) {
        //Play the audio clip on collision
        _audioSource.PlayOneShot(audioClip);
        
        //If the duck collides with an object on layer 6 or 7 (enemy or player)
        if (other.gameObject.layer == 6 || other.gameObject.layer == 7) {
            
            //If the object collided with has a Health component
            var health = other.gameObject.GetComponentInChildren<Health>();
            if (health != null)
            {
                //Apply damage to the object collided with
                health.Damage(damage, other.transform.position);
            }
        }
    }
}
