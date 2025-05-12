using System;
using System.Collections;
using Inventory;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts {
    /// <summary>
    /// Inventory save component
    /// </summary>
    public class InventorySaveComponent : BaseSaveComponent
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private SaveData myData = new SaveData();


        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of save data</param>
        public override void LoadSaveDataFromString(string String) {
            myData = JsonUtility.FromJson<SaveData>(String);
            StartCoroutine(WaitToLoad());
        }

        /// <summary>
        /// Waits a frame, then loads the data
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitToLoad()
        {
            yield return new WaitForEndOfFrame();
            LoadInventorySlots();
        }

        /// <summary>
        /// Loads the inventory slots from the save data
        /// </summary>
        private void LoadInventorySlots() {
            var index = 0;
            foreach (var inventorySlot in myData.inventorySlots) {
                if (inventorySlot.item != null) {
                    InventoryManager.Instance.AddItem(inventorySlot.item, inventorySlot.stackSize, index);
                }
                index++; // Move to the next slot
            }
            
        }

        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself() {

            //Save the data
            myData.inventorySlots = InventoryManager.Instance.inventorySlots;
            
            //Add myself to the save manager
            SaveManager.Instance.AddNotSceneDependantSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        public class SaveData {
            /// <summary>
            /// Array of inventory slots
            /// </summary>
            public InventoryManager.InventorySlot[] inventorySlots = new InventoryManager.InventorySlot[8];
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
