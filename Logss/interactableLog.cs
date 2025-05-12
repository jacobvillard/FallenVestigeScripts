using System.Collections;
using System.Collections.Generic;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;

//Namespace for interactable logs
namespace Logss
{
    /// <summary>
    /// A class that represents an interactable log
    /// </summary>
    public class InteractableLog : MonoBehaviour, IInteractable 
    {
    
        //The log that this object represents
        [SerializeField] private LOG _log;
        [SerializeField] private bool hasBeenPickedUp;

        /// <summary>
        /// Has the log been picked up flag
        /// </summary>
        public bool HasBeenPickedUp
        {
            get => hasBeenPickedUp;
            set => hasBeenPickedUp = value;
        }

        /// <summary>
        /// On start, check if the log has been picked up
        /// </summary>
        private void Start()
        {
            StartCoroutine(FirstTimeLoadInitialise());
        }

        /// <summary>
        /// Initialises the log
        /// </summary>
        /// <returns></returns>
        private IEnumerator FirstTimeLoadInitialise()
        {
            //Yield return the end of the frame to allow the object to be fully loaded
            yield return new WaitForEndOfFrame();

            //If the log has been picked up, turn off the renderers
            if (hasBeenPickedUp)
            {
                TurnOffRenderers();
            }
        }
        
        
        /// <summary>
        /// Returns the log
        /// </summary>
        public void Interact() 
        {
            if(_log == null) return;//If the log is null, return

       
            //Display notification
            var note = _log.isNote ? "note" : "data log";
            var notifTitle =  _log.logName + " " + note;
            GameManager.Instance.DisplayNotification(notifTitle, "You have found a " + note +  ". View it in your watch menu!", _log.sprite);
        
            //Picks up the log
            PickUpLog();
            
            //Turn off the object
            TurnOffRenderers();
        }

        /// <summary>
        /// Picks up the log
        /// </summary>
        public void PickUpLog() 
        {
            //Instantiate log in the progression manager
            ProgressionManager.Instance.RecordLog(_log);
            
            //Set the flag to picked up
            hasBeenPickedUp = true;
        }
        
        
        /// <summary>
        /// Turns off the renderers of the object
        /// </summary>
        public void TurnOffRenderers()
        {
            //Disable the renderers
            foreach (var renderer in GetComponentsInChildren<Renderer>()) 
            {
                renderer.enabled = false;
            }
            
            //Disable the children game objects
            for (var i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.SetActive(false);
            }
            
            //Turn off the collider
            foreach (var objectCollider in GetComponentsInChildren<Collider>())
            {
                objectCollider.enabled = false;
            }
        }
    }
}

