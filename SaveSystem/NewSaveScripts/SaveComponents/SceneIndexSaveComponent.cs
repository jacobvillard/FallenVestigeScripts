using System;
using System.Collections;
using System.Collections.Generic;
using Managers.Interfaces;
using Player;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaveSystem.NewSaveScripts {
    
    /// <summary>
    /// Save component for saving scene index [Obsolote]
    /// </summary>
    public class SceneIndexSaveComponent : BaseSaveComponent
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private SceneIndexData myData = new SceneIndexData();
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of data to load</param>
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<SceneIndexData>(String);
            
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Loads save data from save data container
        /// </summary>
        [Button]
        public  void LoadSaveData() {
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Waits till end of frame
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitToLoad()
        {
            yield return new WaitForEndOfFrame();
            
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
            
            //Save the data
            myData.sceneIndex = SceneManager.GetActiveScene().name;
            if (myData.sceneDataMap.ContainsKey(myData.sceneIndex))
            {
                
            }
            
            
            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class SceneIndexData
        {
            /// <summary>
            /// Scene index
            /// </summary>
            public string sceneIndex;
            
            /// <summary>
            /// Scene data map dictionary
            /// </summary>
            public Dictionary<string, string> sceneDataMap = new();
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
