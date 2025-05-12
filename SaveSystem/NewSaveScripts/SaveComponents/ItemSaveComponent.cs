using System;
using Interactables;
using Logss;
using Managers.Interfaces;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts {
    /// <summary>
    /// Save component for items
    /// </summary>
    public class ItemSaveComponent : BaseSaveComponent, ISaveable, ILoadable
    {
        
        ItemInteraction _interactableItem;
        
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private ItemData myData = new();
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of save data</param>
        [Button]
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("[SAVE] Loading data: " + String);
            myData = JsonUtility.FromJson<ItemData>(String);
    
            if (myData == null)
            {
                Debug.LogError("[SAVE] Failed to deserialize JSON data!");
            }
    
            LoadSaveData();
        }
        
        /// <summary>
        /// Loads the save data from the save data container
        /// </summary>
        [Button]
        public void LoadSaveData() 
        {
            _interactableItem = GetComponent<ItemInteraction>();
            if (_interactableItem == null)
            {
                Debug.LogError("[SAVE] Failed to find ItemInteraction component!");
                return;
            }

            Debug.Log("[SAVE] Found ItemInteraction component, applying saved data.");
            _interactableItem.hasBeenPickup = myData.hasBeenPickedUp;

            if(myData.hasBeenPickedUp) {
                Debug.Log("[SAVE] Item was picked up before, disabling meshes.");
                _interactableItem.DisableMeshes();
            } else {
                Debug.Log("[SAVE] Item was not picked up.");
            }
        }


        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself()
        {
            
            // APPLY
            var _interactableItem = GetComponent<ItemInteraction>();
            myData.hasBeenPickedUp = _interactableItem.hasBeenPickup;
            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("[SAVE] Saving " + ID);
            Debug.Log("[SAVE] saved: " + myData.hasBeenPickedUp);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class ItemData
        {
            /// <summary>
            /// has the item been picked up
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
