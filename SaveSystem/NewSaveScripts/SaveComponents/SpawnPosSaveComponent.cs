using System;
using Managers.Interfaces;
using SaveSystem.NewSaveScripts;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
    /// Save component example script
    /// </summary>
    public class SpawnPosSaveComponent : BaseSaveComponent, ISaveable, ILoadable
    {
        // TODO: [RenameVariables]
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private SaveData myData = new SaveData();
        
        [SerializeField]
        private UnityEvent onSaveEvent;
        
        private SceneSpawnPositionUpdater _sceneSpawnPositionUpdater;
        
        /// <summary>
        /// Grabs the scene spawn position updater
        /// </summary>
        private void Start()
        {
            _sceneSpawnPositionUpdater = GetComponent<SceneSpawnPositionUpdater>();
        }
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String"></param>
        public override void LoadSaveDataFromString(string String) {
            myData = JsonUtility.FromJson<SaveData>(String);
            _sceneSpawnPositionUpdater.spawnLocation = myData.spawnLocation;
        }

        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself() {

            var hasChanged = myData.spawnLocation != _sceneSpawnPositionUpdater.spawnLocation;
            
            //Return if nothing has changed
            if (!hasChanged) 
            {
                return;
            }
            //Save the data
            myData.spawnLocation = _sceneSpawnPositionUpdater.spawnLocation;
            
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
            public Vector3 spawnLocation;
        }
        
        /// <summary>
        /// Returns the save data as a string
        /// </summary>
        /// <returns>The json save data</returns>
        public override string GetSaveDataAsString()
        {
            SaveDataAboutMyself();
            Debug.Log("Returning data " + myData + " will be sent as " + JsonUtility.ToJson(myData));
            return JsonUtility.ToJson(myData);
        }
    }