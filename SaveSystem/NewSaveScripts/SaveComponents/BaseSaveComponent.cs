using System;
using Managers.Interfaces;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    
    /// <summary>
    /// The base save component, you can inherit from this class to save data
    /// </summary>
    public class BaseSaveComponent : MonoBehaviour, ISaveable, ILoadable
    {
        
        /// <summary>
        /// The ID of the object
        /// </summary>
        [SerializeField] private string _id;
        
        /// <summary>
        /// The unique save ID of the object
        /// </summary>
        public string ID
        {
            get => _id;
            private set => _id = value;
        }
        
        /// <summary>
        /// When you reset the component it will generate a new GUID
        /// </summary>
        [Button]
        public void ResetIDs()
        {
            UpdateGuid(true);
        }
        
        /// <summary>
        /// On validate it will update the GUID
        /// </summary>
        private void OnValidate()
        {
            UpdateGuid(false);
        }
        
        /// <summary>
        /// Do not hide this awake method
        /// </summary>
        protected void Awake() {
            SaveManager.Save += SaveDataAboutMyself;
        }

        /// <summary>
        /// Updates the GUID of the object
        /// </summary>
        /// <param name="force">Forces the guid to regenerate if true</param>
        private void UpdateGuid(bool force)
        {
#if UNITY_EDITOR
            // If a prefab and the ID is the same as the prefab source, regenerate the ID
            var shouldRegenerateID = false;
            if (UnityEditor.PrefabUtility.IsPartOfPrefabInstance(this))
            {
                var prefabSource =
                    (UnityEditor.PrefabUtility.GetCorrespondingObjectFromSource(this) as BaseSaveComponent);
                    shouldRegenerateID = shouldRegenerateID || prefabSource.ID == _id;
            }

            shouldRegenerateID = shouldRegenerateID || string.IsNullOrEmpty(ID) || force;
            
            // If the ID is null or empty, generate a new one
            if (shouldRegenerateID) {
                
                // Counter to make sure we don't get stuck in a loop
                var counter = 0;
                while (counter < 10) {
                    
                    // Generate a new ID
                    ID = SaveManager.GenerateUniqueID();
                    
                    // If the ID is already in the backups, increment the counter
                    if (IDBackupUtility.IsIDInBackups(ID)) {
                        counter++;
                    }
                    // Else, backup the ID and break the loop
                    else {
                        IDBackupUtility.BackupID(ID, gameObject.name, GetType().Name);
                        break;
                    }
                }
                
                // If the counter is greater than 10, log an error
                if (counter >= 10) {
                    Debug.LogError("Could not generate a unique ID for " + gameObject.name + " of type " + GetType().Name);
                }
       
            }

            
#endif
        }
        
        
        /// <summary>
        /// This will load the save data from a string
        /// </summary>
        /// <param name="String">The save data string</param>
        /// <exception cref="NotImplementedException"></exception>
        public virtual void LoadSaveDataFromString(string String) {
            throw new NotImplementedException();
        }
        
        /// <summary>
        /// This will save the data about the object
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public virtual void SaveDataAboutMyself()
        {
            //throw new NotImplementedException();
        }
        
        /// <summary>
        /// Gets the save data as a string for the save manager
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public virtual string GetSaveDataAsString()
        {
            throw new NotImplementedException();
        }
        
        /// <summary>
        /// On destroy, unsubscribe from the save manager
        /// </summary>
        private void OnDestroy() {
            SaveManager.Save -= SaveDataAboutMyself;
        }

     
    }
}