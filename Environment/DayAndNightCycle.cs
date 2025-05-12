using Menus;
using UnityEngine;
using UnityEngine.Serialization;

//Namespace for the environment
namespace Environment {
    
    /// <summary>
    /// Handles the day and night cycle
    /// </summary>
    public class DayAndNightCycle : Singleton<DayAndNightCycle> {
    
        /// <summary>
        /// A reference to the sun
        /// </summary>
        [SerializeField] private GameObject sunLightGameObject;  
        
        [Header("Daylight cycle values")]
        [SerializeField] private float dayMinutes = 15f;   //The amount of minutes in a day         
        [SerializeField] private float nightMinutes = 10f; //The amount of minutes in a night       
        [SerializeField] private SleepMenu sleepMenu;      //The sleep menu
    
        /// <summary>
        /// Current time of day
        /// </summary>
        public float startTime = 6f;     //The start time of the day   
        [FormerlySerializedAs("_currentTime")] public float currentTime;        
        
        /// <summary>
        /// Boolean to check if it is daytime
        /// </summary>
        public bool isDayTime;
        
        /// <summary>
        /// boolean to check if the time is being loaded
        /// </summary>
        public bool isloadingTime;

        // Move into the GameManager
        public delegate void DayNightChangeDelegate(bool isDayTime);
        public event DayNightChangeDelegate OnDayNightChange;
   
        
        private void Start() {
            if (!isloadingTime) {
                //Set the current time to the start time
                currentTime = startTime;
            }
            
            //Find the sleep menu
            sleepMenu = FindObjectOfType<SleepMenu>();
        
            //If the sun light game object is not set, set it to this game object
            if (sunLightGameObject == null) {
                sunLightGameObject = gameObject;
            }

            //Subscribe to the sleep menu event
            SleepMenu.SleepDayReset += OnSleepDayReset;
        }

        private void Update() {
            UpdateTimeOfDay();
            UpdateLightRotation();
        }

        /// <summary>
        /// Updates the time of day using the _currentTime variable, acts as an internal clock
        /// </summary>
        private void UpdateTimeOfDay() 
        {
            //Store the previous day time
            var previousDayTime = isDayTime;
        
            //Set the time based on delta time, start time and amount of minutes in day/night
            if (currentTime >= startTime && currentTime < startTime + 12f) 
            {
                isDayTime = true;
                currentTime += (Time.deltaTime / (dayMinutes * 60f)) * 12f;
            }
            else 
            {
                isDayTime = false;
                currentTime += (Time.deltaTime / (nightMinutes * 60f)) * 12f;
            
            }

            //Reset the time so it does not go above 24 hours
            if (currentTime >= 24f) currentTime = 0f; 
        
            //Check if the day time has changed
            if (previousDayTime != isDayTime) 
            {
                OnDayNightChange?.Invoke(isDayTime);
            }
        }
        
        /// <summary>
        /// Set the time of day
        /// </summary>
        /// <param name="time"></param>
        public void SetTime(float time) 
        {
            currentTime = time;
        }

        /// <summary>
        /// Update the rotation of the sun
        /// </summary>
        private void UpdateLightRotation() 
        {
            float sunRotationX;

            //Daytime calculation
            if (currentTime >= startTime && currentTime < startTime + 12f)
            {
                sunRotationX = (currentTime - startTime) / 12 * 180f;
            }
            else 
            {
                sunRotationX = 180f + ((currentTime - (24f - startTime)) / 12f) * 180f; 
            }
        
            //Set the rotation
            sunLightGameObject.transform.rotation = Quaternion.Euler(sunRotationX, -90f, 0f);
        }

        /// <summary>
        /// Function to reset the day
        /// </summary>
        private void OnSleepDayReset()
        {
            currentTime = 6f;
            Debug.Log("Day Reset" +currentTime);
        }
    }
}
