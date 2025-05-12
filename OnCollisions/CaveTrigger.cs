using Managers;
using Managers.SingletonManagers;
using UnityEngine;

/// <summary>
/// Update the GameManager when the player enters or exits a cave
/// </summary>
public class CaveTrigger : MonoBehaviour 
{
    //Flag to check if the player is in a cave
    [SerializeField] private bool playerInCave = true;

    /// <summary>
    /// When the player collides with the cave trigger, change the cave status
    /// </summary>
    /// <param name="other">The gameobject that was collided with</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 6)
        {
            GameManager.Instance.CaveStatusChange(playerInCave);
        }
    }
}


