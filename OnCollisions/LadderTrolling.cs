using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Script for ladder trolling
/// </summary>
public class LadderTrolling : MonoBehaviour
{
    //Variables
    [SerializeField] private List <GameObject> ladderToDestroy;
    [SerializeField] private List <GameObject> ladderToFall;
    [SerializeField] private List <GameObject> PreventClimbing;

  
   

    /// <summary>
    /// On player collision destroy the ladder and make it fall
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            foreach (var ladder in ladderToDestroy)
            {
                Destroy(ladder);
            }
             
            foreach (var LadderParent in ladderToFall)
            {
                Rigidbody rb = LadderParent.GetComponent<Rigidbody>();
    
              
                if (rb == null)
                {
                    rb = LadderParent.AddComponent<Rigidbody>();
                }
    
                
                rb.useGravity = true;  
               // rb.isKinematic = false;
            }
            
            foreach (var Ladderclimbable in PreventClimbing)
            {
                Ladderclimbable.GetComponent<BoxCollider>().enabled = false;
    
            }
            StartCoroutine(LadderPlayerTrappedPrevention());
            
        }
    }

    /// <summary>
    /// Deactivates the ladders after 10 seconds to prevent the player from getting stuck
    /// </summary>
    /// <returns></returns>
    private IEnumerator LadderPlayerTrappedPrevention()
    {
        yield return new WaitForSeconds(10);
        foreach (var LadderParent in ladderToFall)
        {
            LadderParent.SetActive(false);

        }
        
    }
}
        
   

