using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts 
{
    /// <summary>
    /// Save component for battery input switches
    /// </summary>
    public class BatteryInputSwitchSaveComponent : BaseSaveComponent
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private BatteryInputSwitchSaveData myData = new ();

        private BatteryInputSwitch _batteryInputSwitch;

        /// <summary>
        /// On start, get the battery input switch component
        /// </summary>
        private void Start()
        {
            _batteryInputSwitch = gameObject.GetComponent<BatteryInputSwitch>();
        }
        
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The save data string</param>
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<BatteryInputSwitchSaveData>(String);
            
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Starts the coroutine to load the save data
        /// </summary>
        [Button]
        public void LoadSaveData() 
        {
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Yields a frame, then loads the data
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitToLoad()
        {
            yield return new WaitForEndOfFrame();
            _batteryInputSwitch = gameObject.GetComponent<BatteryInputSwitch>();
            _batteryInputSwitch.CurrentAmountOfBatteries = myData.currentAmountOfBatteries;
           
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
            myData.currentAmountOfBatteries = _batteryInputSwitch.CurrentAmountOfBatteries;

            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class BatteryInputSwitchSaveData
        {
            /// <summary>
            /// Current amount of batteries
            /// </summary>
            public int currentAmountOfBatteries;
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