using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    // TODO: [RenameVariables]
    /// <summary>
    /// Handles the saving and loading of the power switch data
    /// </summary>
    public class PowerSwitchSaveComponent : BaseSaveComponent
    {
        [SerializeField] private PowerSwitchSaveSaveData myData = new();

        private PowerSwitch _powerSwitch;
        
        /// <summary>
        /// Grabs the power switch component
        /// </summary>
        private void Start()
        {
            _powerSwitch = gameObject.GetComponent<PowerSwitch>();
        }
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string to be loaded</param>
        public override void LoadSaveDataFromString(string String)
        {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<PowerSwitchSaveSaveData>(String);

            StartCoroutine(WaitToLoad());
        }

        /// <summary>
        /// Loads the save data
        /// </summary>
        [Button]
        public void LoadSaveData()
        {
            StartCoroutine(WaitToLoad());
        }

        /// <summary>
        /// Delays the loading of data
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitToLoad()
        {
            yield return new WaitForEndOfFrame();
            _powerSwitch = gameObject.GetComponent<PowerSwitch>();
            _powerSwitch.hasInteracted = myData.hasInteracted;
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
            myData.hasInteracted = _powerSwitch.hasInteracted;

            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);

            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class PowerSwitchSaveSaveData
        {
            public bool hasInteracted;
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
