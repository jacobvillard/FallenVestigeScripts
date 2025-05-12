using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// Save component for barrels
    /// </summary>
    public class BarrelSaveComponent : BaseSaveComponent
    {
        private Barrel _barrel;

        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private BarrelSaveData myData = new();
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String"></param>
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<BarrelSaveData>(String);
            
            LoadSaveData();
        }
        
        /// <summary>
        /// Loads the save data from the save data container
        /// </summary>
        [Button]
        public void LoadSaveData() 
        {
            _barrel = GetComponent<Barrel>();
            //Debug.LogError(_barrel);
            //Debug.LogError(myData.hasExploded);
            _barrel.HasExploded = myData.hasExploded;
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
            _barrel = GetComponent<Barrel>();
            myData.hasExploded = _barrel.HasExploded;
            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class BarrelSaveData
        {
            /// <summary>
            /// Flag to check if the barrel has exploded
            /// </summary>
            public bool hasExploded;
            
            /// <summary>
            /// Barrel identifier
            /// </summary>
            public int barrelIdentifier;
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