using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts 
{
    /// <summary>
    /// Save component for deadlock switches
    /// </summary>
    public class DeadlockSwitchSaveComponent : BaseSaveComponent
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private DeadlockSwitchSaveData myData = new ();

        private DeadlockSwitch _deadlockSwitch;
        
        /// <summary>
        /// On start, get the deadlock switch component
        /// </summary>
        private void Start()
        {
            _deadlockSwitch = gameObject.GetComponent<DeadlockSwitch>();
        }

        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The save data string</param>
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<DeadlockSwitchSaveData>(String);
            
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Loads the save data from the save data container
        /// </summary>
        [Button]
        public void LoadSaveData() 
        {
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Waits a frame, then loads the data
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitToLoad()
        {
            yield return new WaitForEndOfFrame();
            _deadlockSwitch = gameObject.GetComponent<DeadlockSwitch>();
            _deadlockSwitch.CanInteract = myData.canInteract;
           
        }

        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself()
        {
            var hasChanged = false;
            foreach (var value in myData.GetType().GetFields())
            {
                if (value.GetValue(myData) != null)
                {
                    hasChanged = true;
                }
                
            }

            //Return if nothing has changed
            if (!hasChanged) 
            {
                return;
            }
            
            // APPLY
            myData.canInteract = _deadlockSwitch.CanInteract;

            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class DeadlockSwitchSaveData
        {
            /// <summary>
            /// Flag to check if the deadlock switch can be interacted with
            /// </summary>
            public bool canInteract = true;
        }
        
        /// <summary>
        /// Returns the save data as a string
        /// </summary>
        /// <returns></returns>
        public override string GetSaveDataAsString()
        {
            SaveDataAboutMyself();
            Debug.Log("Returning data " + myData + " will be sent as " + JsonUtility.ToJson(myData));
            return JsonUtility.ToJson(myData);
        }
        
    }
}