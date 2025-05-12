using System;
using Managers.Interfaces;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// Save component example script
    /// </summary>
    public class BaseSaveComponentExample : BaseSaveComponent, ISaveable, ILoadable
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private SaveData myData = new SaveData();

        /// <summary>
        /// The testing int
        /// </summary>
        public int testingInt = 0;
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String"></param>
        public override void LoadSaveDataFromString(string String) {
            myData = JsonUtility.FromJson<SaveData>(String);
            testingInt = myData.testingInt;
        }

        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself() {

            var hasChanged = myData.testingInt != testingInt;
            
            
            //Return if nothing has changed
            if (!hasChanged) 
            {
                return;
            }
            //Save the data
            myData.testingInt = testingInt;
            
            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        public class SaveData {
            /// <summary>
            /// An example int
            /// </summary>
            public int testingInt;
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