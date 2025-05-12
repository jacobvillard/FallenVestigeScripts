using System;
using Interactables;
using Logss;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts {
    
    /// <summary>
    /// This class is used to save the state of dropped items
    /// </summary>
    public class DroppedItemSaveComponent : BaseSaveComponent
    {
        
        private ItemInteraction _interactableItem;

        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private InteractableLogSaveData myData = new();
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of data</param>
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
            _interactableItem = GetComponent<ItemInteraction>();
            _interactableItem.hasBeenPickup = myData.hasBeenPickedUp;
            _interactableItem.DisableMeshes();
        }

        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself()
        {
            
            var _interactableItem = GetComponent<ItemInteraction>();
            
            if(_interactableItem) {
                myData.hasBeenPickedUp = _interactableItem.hasBeenPickup;;
            }
            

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
