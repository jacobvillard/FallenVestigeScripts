using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// On trigger, trip the swim current
/// </summary>
public class TripSwimCurrent : MonoBehaviour
{
    //Reference to the SwimCurrent script
    [SerializeField] private SwimCurrent swimCurrent;
    
    /// <summary>
    /// On start, check if the swimCurrent script is assigned
    /// </summary>
    void Start()
    {
        if(swimCurrent == null)
        {
            Debug.LogError("SwimCurrent script is not assigned to the object");
        }
    }


    /// <summary>
    /// Set the trippedCurrent flag to true when the player enters the trigger, this changes direction of the swim current
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Player")) {
            swimCurrent.trippedCurrent = true;
        }
    }
}
