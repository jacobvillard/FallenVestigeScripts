using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using System.Collections;
using Environment;
using Managers;
using SaveSystem.NewSaveScripts;
using UnityEngine.SceneManagement;

/// <summary>
/// Event that is called when the player assigns a file name
/// </summary>
public delegate void StartAssignFileName();

/// <summary>
/// Event that is called when the player health changes
/// </summary>
public delegate void ChangeHealth(float playerHealth);

/// <summary>
/// handles the saving and loading of data [Obsolete]
/// </summary>
public class SaveData : Singleton<SaveData>
{
    // todo: save the following: 
    // objectives
    // inventory/backpack including battery and index
    // objectives
    // Make not of permanent destruction bridges, barrels, completed camps
    // Ensure the item/loot are saved correctly to prevent reloading for infinite resources
    // Save the state of doors
    // Save the state of the weather
    // Save the state of bunkers
    // Save the state of the sleeping option
    
    [SerializeField] protected DayAndNightCycle dayAndNightCycle; 
    [SerializeField] private MainSaveMenu mainSaveMenu; 
    
    /// <summary>
    /// Event that is called when the player chooses a file
    /// </summary>
    public event StartAssignFileName StartAssignFileName;
    [SerializeField] protected Health playerController;
    

    [SerializeField] protected FileMenu filemenu;

    /// <summary>
    /// Save directory
    /// </summary>
    public string saveDirectory;
    [SerializeField] protected string fileName;
    
    private float _playerHealth;
    protected string Path;
    /// <summary>
    ///   the difficulty of the game 
    /// </summary>
    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
        Apocalyptic,
        Custom
    }
    
    /// <summary>
    /// when saving is available
    /// </summary>
    public enum SavingOptions
    {
        Anywhere,
        SuitableLocations,
        MotherShipOnly,
        None
    }
    
    /// <summary>
    /// the rate of recovery for health
    /// </summary>
    public enum HealthRecoveryRate
    {
        Fast,
        Slow,
        None
    }

    /// <summary>
    /// strength of the enemy
    /// </summary>
    public enum EnemyStrength
    {
        Weak,
        Average,
        Strong,
        Extraterrestrial
    }
        
    /// <summary>
    /// spawn rate for respawnable items
    /// </summary>
    public enum ItemSpawnRate
    {
        Abundant,
        Normal,
        Scarce,
        None
    }

    /// <summary>
    /// Current difficulty of the game
    /// </summary>
    public Difficulty currentDifficulty;
    
    /// <summary>
    /// Health recovery rate
    /// </summary>
    public HealthRecoveryRate currentHealthRecoveryRate;
    
    /// <summary>
    /// Enemy strength
    /// </summary>
    public EnemyStrength currentEnemyStrength;
    
    /// <summary>
    /// Item spawn rate
    /// </summary>
    public ItemSpawnRate currentItemSpawnRate;
    
    /// <summary>
    /// Current saving options
    /// </summary>
    public SavingOptions currentSavingOptions;
    
    /// <summary>
    /// Subscribes to the scene loaded event on enable
    /// </summary>
    private void OnEnable()
    {
        //Debug.LogError("OnEnable was called");
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    /// <summary>
    /// Unsubscribes from the scene loaded event on disable
    /// </summary>
    private void OnDisable()
    {
        //Debug.LogError("OnDisable was called");
        SceneManager.sceneLoaded -= OnSceneLoaded; 
    }

    /// <summary>
    /// Grabs the directory and handles events
    /// </summary>
    private new void Awake()
    {
        base.Awake();
        
        DontDestroyOnLoad(gameObject);
        
        // Set the path to the save directory
        // checks if the directory exists and if it doesn't it creates one.
        saveDirectory = Application.persistentDataPath + "/saves/";
        Directory.CreateDirectory(saveDirectory);
    }

    /// <summary>
    /// Calls the starting file method on start
    /// </summary>
    private void Start()
    {
        StartingFile();
    }
    
    /// <summary>
    /// gets the starting file name 
    /// </summary>
    /// <returns></returns>
    public string GetFileName()
    {
        return fileName;
    }
    
    /// <summary>
    ///  the class for savable variables
    /// </summary>
    [System.Serializable]
    public class SaveDataModel
    {

        /// <summary>
        /// The time of day
        /// </summary>
        public float timeOfDay;
        
        /// <summary>
        /// Pistol ammo
        /// </summary>
        public int pistolAmmo;
        
        /// <summary>
        /// Rifle ammo
        /// </summary>
        public int rifleAmmo;
        
        /// <summary>
        /// Arrow count
        /// </summary>
        public int arrowCount;
        //public Item lastEquippedItem;
        //public Item currentEquippedItem;
        
        /// <summary>
        /// Active objectives
        /// </summary>
        public List<Objective> activeObjectives;
        
        /// <summary>
        /// Completed objectives
        /// </summary>
        public List<Objective> completedObjectives;
        
        /// <summary>
        /// Difficulty of the game
        /// </summary>
        public Difficulty difficulty;
        
        /// <summary>
        /// Saving options
        /// </summary>
        public SavingOptions savingOptions;
        
        /// <summary>
        /// Health recovery rate
        /// </summary>
        public HealthRecoveryRate healthRecoveryRate;
        
        /// <summary>
        /// Enemy strength
        /// </summary>
        public EnemyStrength enemyStrength;
        
        /// <summary>
        /// Item spawn rate
        /// </summary>
        public ItemSpawnRate itemSpawnRate;
        
        /// <summary>
        /// Item inventory
        /// </summary>
        public List<Item> itemInventory;
        
        /// <summary>
        /// Used battery indices
        /// </summary>
        public List<int> usedBatteryIndices;
        
        /// <summary>
        /// Integer for the held battery
        /// </summary>
        public int HeldBattery;
        
        /// <summary>
        /// Powered doors indices
        /// </summary>
        public List<int> poweredDoorsIncidies;
        
        /// <summary>
        /// Completed camps
        /// </summary>
        public List<int> completedCamps;
        
        /// <summary>
        /// One time use weapons
        /// </summary>
        public List<int> OneTimeUseWeapons;
        
        /// <summary>
        /// Exploded barrels
        /// </summary>
        public List<int> ExplodedBarrels;
        
        /// <summary>
        /// Flag to determine if the bridge is destroyed
        /// </summary>
        public bool isBridgeDestroyed;
        
        /// <summary>
        /// Weather type
        /// </summary>
        public WeatherManager.WeatherType _currentWeatherType;
        
        /// <summary>
        /// Time since the last weather change
        /// </summary>
        public float _timeSinceLastWeatherChange;
        
        /// <summary>
        /// Weather duration timer
        /// </summary>
        public float weatherDurationTimer;
        
        /// <summary>
        /// From a save
        /// </summary>
        public bool fromASave;
        // time sine and weather 
    }
    
    [SerializeField] protected SaveDataModel saveData;

    /// <summary>
    /// When the scene loads checks the scene and runs code depending on scene
    /// </summary>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        var currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == "Main")
        {
            // TODO: CHECK THIS
            //player = GameObject.Find("Player");
            dayAndNightCycle = FindObjectOfType<DayAndNightCycle>();
            filemenu =FindObjectOfType<FileMenu>();
            //playerController =  GameManager.Instance.player.GetComponent<Health>();
            filemenu.OnFileChosen += SaveGame;
           
            Debug.Log($"{name} was called");
            
            if (!string.IsNullOrEmpty(fileName))
            {
                CheckFilePopulation(fileName);
                LoadGame(fileName);
              
            }
            
            /*
            else if (player != null && player.transform.position == Vector3.zero)
            {
                player.transform.position = new Vector3(0, 0, 0);
                var playerNew = GameObject.Find("Player");
                var characterController = playerNew.GetComponent<CharacterController>();
                characterController.enabled = false;
                player.transform.position =  new Vector3(252.215f, 6.32f, 861.6f);
                characterController.enabled = true;
            }*/
        }
        else if (currentScene.name == "Main Menu")
        {
            mainSaveMenu = FindObjectOfType<MainSaveMenu>();
            StartAssignFileName?.Invoke();
            Debug.Log("I will grab you");
            _loadedData = false;
        }
    }
    /// <summary>
    /// the latest file that was saved.
    /// gets the last file that was saved and sets it as the file name
    /// </summary>
    private void StartingFile()
    {
        if (Directory.Exists(saveDirectory))
        {
            var files = Directory.GetFiles(saveDirectory);

            if (files.Length == 0)
            {
                return;
            }
            
            string mostRecentFile = null;
            var latestCreationTime = DateTime.MinValue;
            
            foreach (var file in files)
            {
                var creationTime = File.GetCreationTime(file);
                
                if (creationTime > latestCreationTime)
                {
                    mostRecentFile = file;
                    latestCreationTime = creationTime;
                }
            }
            
            if (mostRecentFile != null)
            {
                Debug.Log("Most recent file: " + mostRecentFile);
                Debug.Log("Creation time: " + latestCreationTime);

                var mostRecentFileName =System.IO.Path.GetFileName(mostRecentFile);
                fileName = mostRecentFileName.Trim();
         
                if (fileName.EndsWith(".json"))
                {
                    fileName = fileName.Substring(0, fileName.Length - 5); 
                }

                Debug.Log(fileName);
            }
            else
            {
                Debug.Log("No files found.");
            }
        }
    }

    /// <summary>
    ///  filename from button clicks
    /// </summary>
    /// <param name="fileNameString"></param>
    public void ClickedName(string fileNameString)
    {
        fileName = fileNameString;
    }

    /// <summary>
    /// sets the difficulty of the game
    /// </summary>
    /// <param name="stringFileName"></param>
    public void SetDifficultyOnClick(string stringFileName)
    {
        
        Path = System.IO.Path.Combine(saveDirectory, stringFileName + ".json");
        {
            var json = File.ReadAllText(Path);
            saveData = JsonUtility.FromJson<SaveDataModel>(json);   
            currentDifficulty = saveData.difficulty;
            currentSavingOptions = saveData.savingOptions;
            currentEnemyStrength = saveData.enemyStrength;
            currentHealthRecoveryRate = saveData.healthRecoveryRate;
            currentItemSpawnRate = saveData.itemSpawnRate;
        }
        
        //currentHealthRecoveryRate;
        //currentEnemyStrength;
        //currentItemSpawnRate;
        //currentSavingOptions;
    }
    
    /// <summary>
    /// clears the filename variable
    /// </summary>
    public void ClearFileName()
    {
        fileName = null;
    }
    
    /// <summary>
    /// saves the game at the start of the game if the file is empty
    /// </summary>
    /// <param name="stringFileName"></param>
    private void CheckFilePopulation(string stringFileName)
    {
         Path = System.IO.Path.Combine(saveDirectory, stringFileName + ".json");
         
          var fileInfo = new FileInfo(Path);
          if (fileInfo.Length == 0)
          {
              SaveGame();
          }
    }

    /// <summary>
    /// reload the scene when the player dies
    /// </summary>
    public void OnDeath()
    {
        //Debug.Log("this is the death");
        _loadedData = false;
        SceneManager.LoadScene("Main");
        //LoadGame(fileName);
        Time.timeScale = 1;
    }
    
   /* private void FileChosen()
    {
        fileName = mainSaveMenu.fileName;
    }*/
   
    /// <summary>
    /// saves the game when player passes bridge
    /// </summary>
    public void BridgeWentBust()
    {
        SaveGame();
    }
    /// <summary>
    /// saves the game
    /// </summary>
    private void SaveGame()
    { 
        SaveManager.Instance.SaveGame();
        
        if (string.IsNullOrEmpty(fileName))
        {
            //UpdateSaveData();
            Debug.LogWarning("Filename is not set. Unable to save game.");
            
            if (!Directory.Exists(saveDirectory))
            {
                Debug.LogWarning("Save directory does not exist. Creating directory: " + saveDirectory);
                Directory.CreateDirectory(saveDirectory);
            }
            
            var existingFiles = Directory.GetFiles(saveDirectory, "*.json");
            var fileCount = existingFiles.Length;
            fileName =  "File " + (fileCount + 1);
            Path = System.IO.Path.Combine(saveDirectory, fileName + ".json");
            
            var json = SaveManager.Instance.jsonData;
            Debug.Log("SaveGame ran saving " + json);
            File.WriteAllText(Path, json);
            
            Debug.Log("Saved to: " + Path);
            Debug.Log("Persistent Data Path: " + Application.persistentDataPath);
            Debug.Log("Persistent Data Path: " + Application.persistentDataPath);
        }
        else
        {
            //UpdateSaveData();
            Path = System.IO.Path.Combine(saveDirectory, fileName + ".json");
            
            if (!Directory.Exists(saveDirectory))
            {
                Debug.LogWarning("Save directory does not exist. Creating directory: " + saveDirectory);
                Directory.CreateDirectory(saveDirectory);
            }
            
            var json = SaveManager.Instance.jsonData;
            Debug.Log("SaveGame ran saving " + json);
            File.WriteAllText(Path, json);
            
            Debug.Log("Saved to: " + Path);
            Debug.Log("Persistent Data Path: " + Application.persistentDataPath);
            Debug.Log("Persistent Data Path: " + Application.persistentDataPath);
        }
    }
    
    /// <summary>
    /// Loads the game
    /// </summary>
    public void LoadGame(string stringFileName)
    {  
        Debug.Log("LoadGame ran");
        Debug.Log("foldername ias known as" + stringFileName);
        
        Path = System.IO.Path.Combine(saveDirectory, stringFileName + ".json");
        if (File.Exists(Path))
        {  
            var fileInfo = new FileInfo(Path);
            if (fileInfo.Length == 0)
            {
                Debug.LogWarning("Save file is empty: " + Path);
            }
            else
            {
                var json = File.ReadAllText(Path);
                SaveManager.Instance.jsonData = json;
                StartCoroutine(WaitToLoad());
            }
        }
        else
        {
            Debug.LogWarning("Save file not found: " + Path);
            Debug.Log("Attempted to load " + stringFileName +" but it was not found");
        }
    }
    
    /// <summary>
    /// Waits for the end of the frame to load the game
    /// </summary>
    /// <returns></returns>
    private IEnumerator WaitToLoad()
    {
        yield return new WaitForEndOfFrame();
        SaveManager.Instance.LoadGame();
    }

    /// <summary>
    /// Updates the save data
    /// </summary>
    protected void UpdateSaveData()
    {
     
    }
    
    private bool _loadedData;
    
    /*/// <summary>
    /// Applies the loaded data to the game
    /// </summary>
    private void ApplyLoadedData()
    {
        
        
        dayAndNightCycle.currentTime = saveData.timeOfDay;
        Debug.Log("Applying TimeOfDay = " + saveData.timeOfDay);
        
        // List that stores all of the identifiers of the objectives from the active objs copy
        List<int> identifiers = new List<int>();
        List<int> miniIdentifiers = new List<int>();

        if (ProgressionManager.Instance.activeObjectives != null)
        {
            ProgressionManager.Instance.activeObjectivesCopy = new List<Objective>(saveData.activeObjectives);

            // Add to our new list of identifiers
            foreach (var obj in ProgressionManager.Instance.activeObjectivesCopy)
            {
                if (obj.miniObjectives.Count > 0)
                {
                    identifiers.Add(obj.objectiveIdentifier);
                    
                    foreach (var miniObj in obj.miniObjectives)
                    {
                        if (miniObj.isComplete)
                        {
                            miniIdentifiers.Add(miniObj.miniObjectiveIdentifier);
                        }
                    }
                }
                else
                {
                    identifiers.Add(obj.objectiveIdentifier);
                }
            }
            
            // If we want to check the identfiers numbers for debugging
            //Debug.LogError(string.Join(", ", identifiers));
            //Debug.LogError(string.Join(", ", miniIdentifiers));

            // Check every obj in objective list, if one matches the identifier, activate it
            foreach (var obj in ProgressionManager.Instance.objectiveList)
            {
                // Check if the identifier exists in the list
                if (identifiers.Contains(obj.objectiveIdentifier)) 
                {
                    if (obj.miniObjectives.Count > 0)
                    {
                        obj.ActivateObjective();
                        ProgressionManager.Instance.TrackActiveObjectives();
                        
                        foreach (var miniObj in obj.miniObjectives)
                        {

                            if (miniIdentifiers.Contains(miniObj.miniObjectiveIdentifier))
                            {
                                //miniObj.isComplete = true;
                                Debug.Log($"We are going to complete {miniObj.miniObjectiveName} based upon the identifier {miniObj.miniObjectiveIdentifier}");
                                ProgressionManager.Instance.CompleteMiniObjective(miniObj.miniObjectiveIdentifier);
                                //ProgressionManager.Instance.TrackActiveObjectives();
                            }
                        }
                    }
                    else
                    {
                        Debug.Log($"We are going to activate {obj.objectiveName} based upon the identifier {obj.objectiveIdentifier}");
                        obj.ActivateObjective();
                        ProgressionManager.Instance.TrackActiveObjectives();
                    }
                }
            }
        }
        
        if (ProgressionManager.Instance.completedObjectives!= null)
        {
            ProgressionManager.Instance.completedObjectives = new List<Objective>(saveData.completedObjectives);
        }
        
        Inventory.InventoryManager.Instance.curColtMags = saveData.pistolAmmo;
        Inventory.InventoryManager.Instance.curRifleMags = saveData.rifleAmmo;
        Inventory.InventoryManager.Instance.curArrows = saveData.arrowCount;
        Inventory.InventoryManager.Instance.itemInventory = saveData.itemInventory;
        
        CompletionManager.Instance.usedBatteryIndices = saveData.usedBatteryIndices;
        CompletionManager.Instance.HeldBattery = saveData.HeldBattery;
        CompletionManager.Instance.poweredDoorsIndicies = saveData.poweredDoorsIncidies;
        CompletionManager.Instance.completedCamps = saveData.completedCamps;
        CompletionManager.Instance.OneTimeWeapons = saveData.OneTimeUseWeapons;
        CompletionManager.Instance.ExplodedBarrels = saveData.ExplodedBarrels;
        CompletionManager.Instance.isBridgeDestroyed = saveData.isBridgeDestroyed;
        
        WeatherManager.Instance._currentWeatherType = saveData._currentWeatherType;
        WeatherManager.Instance._timeSinceLastWeatherChange = saveData._timeSinceLastWeatherChange;
        WeatherManager.Instance.weatherDurationTimer = saveData.weatherDurationTimer;
         ProgressionManager.Instance.fromASave = saveData.fromASave;
   

        Debug.Log("We applied data");
        //Inventory.InventoryManager.Instance.currentEquippedItem = saveData.currentEquippedItem;
        //Inventory.InventoryManager.Instance._lastEquippedItem = saveData.lastEquippedItem;
       
        
        DataLoaded?.Invoke();
        _loadedData = true;
    }*/
    
    /// <summary>
    /// Declares the event that is called when the data is loaded
    /// </summary>
    public static event Action DataLoaded;
    
    /// <summary>
    /// unsubscribes on destroy
    /// </summary>
    private void OnDestroy()
    {
        if (filemenu != null)
        {
            filemenu.OnFileChosen -= SaveGame;
        }
    }
}