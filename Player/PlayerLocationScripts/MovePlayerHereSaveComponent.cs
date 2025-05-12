using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// Handles the saving and loading of the MovePlayerHere component [Obsolete]
    /// </summary>
    public class MovePlayerHereSaveComponent : BaseSaveComponent
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private MovePlayerHereSaveData myData = new();

        private MovePlayerHere _movePlayerHere;

        /// <summary>
        /// Grabs the move player here component
        /// </summary>
        private void Start()
        {
            _movePlayerHere = GetComponent<MovePlayerHere>();
        }
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The save data string</param>
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<MovePlayerHereSaveData>(String);
            
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Load the save data
        /// </summary>
        [Button]
        public void LoadSaveData() 
        {
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Load the data after a delay
        /// </summary>
        /// <returns>Enumerator that waits a single frame before continuing</returns>
        private IEnumerator WaitToLoad()
        {
            yield return null;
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
            myData.firstTimeLoad = _movePlayerHere.FirstTimeLoad;

            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class MovePlayerHereSaveData
        {
            public bool firstTimeLoad;
        }
        
        /// <summary>
        /// Returns the save data as a string
        /// </summary>
        /// <returns>The json data as a string</returns>
        public override string GetSaveDataAsString()
        {
            SaveDataAboutMyself();
            Debug.Log("Returning data " + myData + " will be sent as " + JsonUtility.ToJson(myData));
            return JsonUtility.ToJson(myData);
        }
    }
}