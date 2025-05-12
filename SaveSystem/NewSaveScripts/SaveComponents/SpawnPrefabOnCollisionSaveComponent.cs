using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts 
{
    /// <summary>
    /// Spawn prefab on collision save component
    /// </summary>
    public class SpawnPrefabOnCollisionSaveComponent : BaseSaveComponent
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private SpawnPrefabOnCollisionSaveData myData = new ();

        private SpawnPrefabOnCollision _spawnPrefabOnCollision;
        
        /// <summary>
        /// On start we get the spawn prefab on collision component
        /// </summary>
        private void Start()
        {
            _spawnPrefabOnCollision = gameObject.GetComponent<SpawnPrefabOnCollision>();
        }

        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of save data</param>
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<SpawnPrefabOnCollisionSaveData>(String);
            
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        [Button]
        public  void LoadSaveData() 
        {
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Waits for the end of the frame to load the data
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitToLoad()
        {
            yield return new WaitForEndOfFrame();
            _spawnPrefabOnCollision = gameObject.GetComponent<SpawnPrefabOnCollision>();
            _spawnPrefabOnCollision.BeenCollidedWith = myData.beenCollidedWith;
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
            myData.beenCollidedWith = _spawnPrefabOnCollision.BeenCollidedWith;

            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class SpawnPrefabOnCollisionSaveData
        {
            /// <summary>
            /// Boolean to check if the object has been collided with
            /// </summary>
            public bool beenCollidedWith;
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