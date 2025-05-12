using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// Handles the saving and loading of the DoorSwitch component
    /// </summary>
    public class DoorSwitchSaveComponent : BaseSaveComponent
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField] private DoorSwitchSaveData myData = new();

        // TODO: [RenameVariables]
        private DoorSwitch DoorSwitch;

        /// <summary>
        /// Grabs the DoorSwitch component
        /// </summary>
        private void Start()
        {
            DoorSwitch = gameObject.GetComponent<DoorSwitch>();
        }

        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string to load the json data from</param>
        public override void LoadSaveDataFromString(string String)
        {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<DoorSwitchSaveData>(String);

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
        /// Loads the data after a delay
        /// </summary>
        /// <returns>Enumerator that waits until the end of a frame before continuing</returns>
        private IEnumerator WaitToLoad()
        {
            yield return new WaitForEndOfFrame();
            DoorSwitch = gameObject.GetComponent<DoorSwitch>();
            DoorSwitch.IsOpen = myData.isOpen;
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
            myData.isOpen = DoorSwitch.IsOpen;

            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);

            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class DoorSwitchSaveData
        {
            public bool isOpen;
        }

        /// <summary>
        /// Returns the save data as a string
        /// </summary>
        /// <returns>The save data from the json data as a string</returns>
        public override string GetSaveDataAsString()
        {
            SaveDataAboutMyself();
            Debug.Log("Returning data " + myData + " will be sent as " + JsonUtility.ToJson(myData));
            return JsonUtility.ToJson(myData);
        }
    }
}


