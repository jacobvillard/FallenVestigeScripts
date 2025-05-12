using System;
using Logss;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// This class is used to save the state of interactable logs
    /// </summary>
    public class InteractableLogSaveComponent : BaseSaveComponent
    {
        private InteractableLog _interactableLog;

        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private InteractableLogSaveData myData = new();
        
        /// <summary>
        /// On awake, get the interactable log component
        /// </summary>
        private new void Awake()
        {
            //Call the base awake for subscriptions
            base.Awake();
            
            //Get the interactable log component
            _interactableLog = GetComponent<InteractableLog>();
        }
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of save data</param>
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<InteractableLogSaveData>(String);
            
            LoadSaveData();
        }
        
        /// <summary>
        /// Loads the save data from the save data container
        /// </summary>
        [Button]
        public void LoadSaveData() 
        {
            if (myData.hasBeenPickedUp) 
            {
                _interactableLog.PickUpLog();
                _interactableLog.TurnOffRenderers();
            }
        }

        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself()
        {
            
            // APPLY
            _interactableLog = GetComponent<InteractableLog>();
            myData.hasBeenPickedUp = _interactableLog.HasBeenPickedUp;
            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class InteractableLogSaveData
        {
            /// <summary>
            /// Bool to check if the item has been picked up
            /// </summary>
            public bool hasBeenPickedUp;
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