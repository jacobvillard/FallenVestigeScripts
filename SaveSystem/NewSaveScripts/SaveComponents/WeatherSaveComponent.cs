using System;
using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// Save component for the weather manager
    /// </summary>
    public class WeatherSaveComponent : BaseSaveComponent
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private WeatherSaveData myData = new();
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of save data</param>
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<WeatherSaveData>(String);
            
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Loads the save data from a save container
        /// </summary>
        [Button]
        public void LoadSaveData() 
        {
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Waits for the end of the frame to load the data
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitToLoad()
        {
            WeatherManager.Instance.TimeSinceLastWeatherEvent = myData.timeSinceLastWeatherEvent;
            WeatherManager.Instance.ElapsedWeatherEventDuration = myData.elapsedWeatherEventDuration;
            WeatherManager.Instance.WeatherEventOccurring = myData.weatherEventOccurring;
            WeatherManager.Instance.CurrentWeatherType = myData.weatherType;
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
            myData.timeSinceLastWeatherEvent = WeatherManager.Instance.TimeSinceLastWeatherEvent;
            myData.elapsedWeatherEventDuration = WeatherManager.Instance.ElapsedWeatherEventDuration;
            myData.weatherEventOccurring = WeatherManager.Instance.WeatherEventOccurring;
            myData.weatherType = WeatherManager.Instance.CurrentWeatherType;
            
            //Add myself to the save manager
            SaveManager.Instance.AddNotSceneDependantSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class WeatherSaveData
        {
            /// <summary>
            /// Time since the last weather event
            /// </summary>
            public float timeSinceLastWeatherEvent;
            
            /// <summary>
            /// Elapsed weather event duration
            /// </summary>
            public float elapsedWeatherEventDuration;
            
            /// <summary>
            /// Flag for if a weather event is occurring
            /// </summary>
            public bool weatherEventOccurring;
            
            /// <summary>
            /// Weather type
            /// </summary>
            public WeatherManager.WeatherType weatherType;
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