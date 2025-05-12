using System;
using Managers.Interfaces;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// A multiple use save component that utilise unity events to run logic when the data is loaded
    /// </summary>
    public class GenericSaveComponent : BaseSaveComponent, ISaveable, ILoadable
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private SaveData myData = new SaveData();
        
        /// <summary>
        /// A list of serialized events that will be called when the data is loaded
        /// </summary>
        [SerializeField]
        private UnityEvent onSaveEvent;

        /// <summary>
        /// The testing int
        /// </summary>
        public bool tripped = false;
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of save data</param>
        public override void LoadSaveDataFromString(string String) {
            myData = JsonUtility.FromJson<SaveData>(String);
            tripped = myData.tripped;

            if (tripped) {
                onSaveEvent.Invoke();
            }
        }

        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself() {

            var hasChanged = myData.tripped != tripped;
            
            
            //Return if nothing has changed
            if (!hasChanged) 
            {
                return;
            }
            //Save the data
            myData.tripped = tripped;
            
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
            /// Flag for if the switch is tripped
            /// </summary>
            public bool tripped;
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