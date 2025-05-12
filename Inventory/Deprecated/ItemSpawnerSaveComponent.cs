using System;
using System.Collections;
using System.Collections.Generic;
using Inventory;
using SaveSystem.NewSaveScripts;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;

public class ItemSpawnerSaveComponent : BaseSaveComponent
    {
        private ItemSpawner ItemSpawner;

        private void Start()
        {
            Inventory.ItemSpawner ItemSpawner = gameObject.GetComponent<ItemSpawner>(); //Reference to the item spawner
        }
        
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private ItemSaveData myData = new();     
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String"></param>
        public override void LoadSaveDataFromString(string String) 
        {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<ItemSaveData>(String);   
            LoadSaveData();
        }
        
        /// <summary>
        /// Loads the save data
        /// </summary>
        [Button]
        public void LoadSaveData()
        {
            if (myData.SpawnedItem != null)
            {
                if(ItemSpawner == null)
                {
                    ItemSpawner = gameObject.GetComponent<ItemSpawner>(); 
                }
                ItemSpawner.ClearItems(); //Clear the items
                
                //Spawn the items
                foreach (var item in myData.SpawnedItem) {
                    ItemSpawner.SpawnSpecificItem(item);   
                }
                
            }
        }
    
        /// <summary>
        /// Saves the data about myself 
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself()
        {
            if (ItemSpawner == null)
            {
                ItemSpawner = gameObject.GetComponent<ItemSpawner>();
            }
            
            //Canuse and spawned item
            myData.SpawnedItem = ItemSpawner.CurrentSpawnedItem;
            myData.canUse = ItemSpawner.canUse;
            
            
            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
               
            //Debug log
            Debug.Log("Saving " + ID);
        }
    

    
        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class ItemSaveData
        {
            public List<ItemSpawner.SpawnableItems> SpawnedItem = new List<ItemSpawner.SpawnableItems>();
            public bool canUse = true;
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