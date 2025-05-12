using System;
using Managers;
using Managers.SingletonManagers;
using UnityEngine;

namespace Audio {
    /// <summary>
    /// A sound effect component that plays a sound effect when the player is in proximity
    /// </summary>
    public class ProximitySfxComponent : SfxComponent
    {
         [SerializeField] private float proximityDistance = 5f;                                         // The distance the player must be within to trigger the sound
         [SerializeField] private Vector2 intervalRange = new (1f, 5f);                                 // The interval range to play the sound
         [SerializeField] private ProximitySfxType proximitySfxType = ProximitySfxType.Continuous;      // The type of proximity sound effect
         
         // The player object
         private Transform _player;      
         
         // Boolean to track if the player entered proximity
         private bool _playerInProximity;
         
         // Next time we can play a sound (for Continuous mode)
         private float _nextTimeToPlay;

         // Float to store the distance to the player
         private float _distanceToPlayer;
         
         // Boolean to track if the player is in the proximity
         private bool _isInProximity;
         
         // The type of proximity sound effect  
         private enum ProximitySfxType {
             Once,
             EveryTime,
             Continuous
         }
         
         private void Start() 
         {
             // Set the player to the player object
             _player = GameManager.Instance.player.transform;
             
             // Ensure the interval bounds are valid
             if(intervalRange.x > intervalRange.y) 
             {
                 Debug.LogError("Interval lower bound cannot be greater than the upper bound, script will be disabled");
                 Destroy(this);
             }
             

         }
         
         private void Update() 
         {
             // Calculate the distance between the player and the object
             _distanceToPlayer = Vector3.Distance(_player.position, transform.position);
                 
             // Check if the player is in proximity
             _isInProximity = _distanceToPlayer <= proximityDistance;
                
             // If the player is within the proximity distance
             if(_isInProximity) 
             {
                 // Play the sound based on the proximity type
                 switch (proximitySfxType) {
                     case ProximitySfxType.Once:
                         HandleOnce();
                         break;
                     case ProximitySfxType.EveryTime:
                         HandleEveryTime();
                         break;
                     case ProximitySfxType.Continuous:
                         HandleContinuous();
                         break;
                     default:
                         throw new ArgumentOutOfRangeException();
                 }
                 
                 // If the player is in proximity, set the playerInProximity to true
                 _playerInProximity = true;

             }
             else {
                 // If the player is not in proximity, set the playerInProximity to false
                 _playerInProximity = false;
             }
             
           
         }
         
         /// <summary>
         /// Play only the first time the player enters, then destroy.
         /// </summary>
         private void HandleOnce()
         {
             // Play the sound
             PlayProximitySound();
                
             // Remove the script so it never plays again
             Destroy(this);
         }
         
         /// <summary>
         /// Play every time the player enters (from out-of-range to in-range).
         /// </summary>
         private void HandleEveryTime()
         {
             // If the player just entered 
             if (!_playerInProximity)
             {
                 PlayProximitySound();
             }
         }
         
         /// <summary>
         /// While the player is within proximity, continuously play at intervals.
         /// </summary>
         private void HandleContinuous()
         {
             // If the player just entered
             if (!_isInProximity) {
                 _nextTimeToPlay = 0;
                 // todo: stop any existing sound
             }
             
             // Check if we can play a new sound
             if (Time.time >= _nextTimeToPlay) 
             {
                 // Play
                 PlayProximitySound();
                    
                 // Schedule the next time to play
                 _nextTimeToPlay = Time.time + UnityEngine.Random.Range(intervalRange.x, intervalRange.y);
             }
         }
         
         /// <summary>
         /// Play a sound at the location of the object
         /// </summary>
         private void PlayProximitySound()
         {
             PlaySoundAtLocation(SoundAssets.GetRandomSound(), transform.position);
         }
        
         
    }
}
