using System;
using Environment;
using Managers.Interfaces;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// Save component for the Day and Night cycle
    /// </summary>
    public class DaylightCycleSaveComponent : BaseSaveComponent, ISaveable, ILoadable
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private TimeSaveData myData = new ();

        private DayAndNightCycle _dayAndNightCycle;
        
        /// <summary>
        /// Class to hold the save data
        /// </summary>
        [Serializable]
        private class TimeSaveData {
            /// <summary>
            /// Current time of the day
            /// </summary>
            public float currentTime;
            
            /// <summary>
            /// is the time loading
            /// </summary>
            public bool isLoadingTime;
        }
        
        /// <summary>
        /// On start, get the day and night cycle component
        /// </summary>
        private void Start()
        {
            _dayAndNightCycle = GetComponent<DayAndNightCycle>();
        }
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of save data</param>
        public override void LoadSaveDataFromString(string String) 
        {
            myData = JsonUtility.FromJson<TimeSaveData>(String);
            if (!myData.isLoadingTime) {
                _dayAndNightCycle.SetTime(_dayAndNightCycle.startTime);
                Debug.Log("Loading default time");
            }
            else {
                _dayAndNightCycle.SetTime(myData.currentTime);
                Debug.Log("Loading current time");
            }

        }
        
        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself() {
            if( myData.currentTime == 0)return;
            
            //Save the data
            myData.currentTime = _dayAndNightCycle.currentTime;
            
            // Save the time
            myData.isLoadingTime = true;

            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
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
