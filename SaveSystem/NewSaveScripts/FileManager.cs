
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Managers.Interfaces;
using Managers.SingletonManagers;
using SaveSystem.NewSaveScripts;
using SaveSystem.NewSaveScripts.Utility;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles the file management of the game
/// </summary>
public class FileManager : Singleton<FileManager>
{
    private string _saveDirectory; //The directory where the save files are stored
    
    /// <summary>
    /// The name of the save file
    /// </summary>
    public string _saveFileName = ""; 
    
    /// <summary>
    /// Bool to check if the game is in deletion mode
    /// </summary>
    public bool deletionMode;
    

    /// <summary>
    /// Awake is called when the script instance is being loaded
    /// </summary>
    protected override void Awake()
    {
        // Check if an instance already exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Destroy the duplicate FileManager
            return;
        }
        
        // Create the save directory if it doesn't exist
        _saveDirectory = Path.Combine(Application.persistentDataPath, "Saves");
        if (!Directory.Exists(_saveDirectory))
        {
            Directory.CreateDirectory(_saveDirectory);
        }
      
        // Prevent destruction of File Manager
        DontDestroyOnLoad(gameObject);
        
        // Call the base class Awake method
        base.Awake();
    }

    /// <summary>
    /// OnEnable is called when the object becomes enabled and active
    /// </summary>
    void OnEnable()
    {
        // Subscribe to the scene loaded event
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    /// <summary>
    /// Start is called before the first frame update
    /// </summary>
    void Start()
    {
        Debug.Log("Start");
    }

    /// <summary>
    /// OnDisable is called when the object becomes disabled
    /// </summary>
    void OnDisable()
    {
        // Unsubscribe from the scene loaded event
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    /// <summary>
    /// When the scene loads checks the scene and runs code depending on scene
    /// </summary>
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // If the scene is not the main menu
        if (scene.name != "Main Menu")
        {
            // Load the game
            LoadGame(_saveFileName);
           
        }
        Refreshkeybinds();
        SaveManager.Instance.ClearSceneSaves();
        
    }
    
    /// <summary>
    /// Refreshes the keybinds for all IRefreshKeybindings in the scene
    /// </summary>
    public void Refreshkeybinds() 
    {
        // Fetch all ILoadables in the current scene
        var resfrehsables = FindObjectsOfType<MonoBehaviour>().OfType<IRefreshKeybindings>().ToList();
        foreach (var refreshable in resfrehsables)
        {
            refreshable.RefreshKeybindings();
        }
    }


    /// <summary>
    /// Creates a save file
    /// </summary>
    /// <param name="saveName">The name of the save</param>
    public void CreateSaveFile(string saveName)
    {
        var folderName = saveName; // Save folder name
        var saveFolderPath = Path.Combine(_saveDirectory, folderName);

        if (!Directory.Exists(saveFolderPath))
        {
            Debug.Log($"Creating save folder: {saveFolderPath}");
            Directory.CreateDirectory(saveFolderPath);
        }

    }

    /// <summary>
    /// saves the game
    /// </summary>
    public void SaveGame()
    {
        SaveManager.Instance.SaveGame();
        
        if (string.IsNullOrEmpty(_saveFileName))
        {
            Debug.LogError("Save name cannot be empty!");
            return;
        }

        var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss"); // Timestamp
        var folderName = _saveFileName; // Save folder name
        var saveFolderPath = Path.Combine(_saveDirectory, folderName);

        if (!Directory.Exists(saveFolderPath))
        {
            Debug.Log($"Creating save folder: {saveFolderPath}");
            Directory.CreateDirectory(saveFolderPath);
        }

        var jsonFilePath = Path.Combine(saveFolderPath, "save.json");
        var screenshotPath = Path.Combine(saveFolderPath, "thumbnail.png");
        var jsonData = SaveManager.Instance.jsonData;
        if (!string.IsNullOrEmpty(jsonData))
        {
            // Create a structured JSON object with save name and timestamp
            var saveData = new SaveFileData
            {
                saveName = _saveFileName,
                timestamp = timestamp,
                data = jsonData,
                sceneDataMap = new Dictionary<string, string>()
            };

            var jsonToSave = JsonUtility.ToJson(saveData, true);
            EnchantmentTableCipher.SaveEncryptedJson(jsonFilePath, jsonToSave);
            //File.WriteAllText(jsonFilePath, jsonToSave);
            Debug.Log($"Game saved: {jsonFilePath}");

            // Capture screenshot
            StartCoroutine(CaptureScreenshot(screenshotPath));
        }
        else
        {
            Debug.LogError("Failed to save: JSON data is empty!");
        }
    }


    private bool _pauseCanvasWasActive;
    
    /// <summary>
    /// flag to check if the pause canvas was active, so it can be disabled in the GameManager when going to main as FileManager persists
    /// </summary>
    public bool PauseCanvasWasActive
    {
        get => _pauseCanvasWasActive;
        set => _pauseCanvasWasActive = value;
    }
    
    /// <summary>
    /// Captures a screenshot and saves it as a PNG.
    /// </summary>
    private IEnumerator CaptureScreenshot(string filePath)
    {
        if (GameManager.Instance.pauseCanvas.gameObject.activeSelf)
        {
            _pauseCanvasWasActive = true;
        }
        
        GameManager.Instance.pauseCanvas.SetActive(false);
        
        
        yield return new WaitForEndOfFrame();
        ScreenCapture.CaptureScreenshot(filePath);
        Debug.Log($"Screenshot saved: {filePath}");

        if (_pauseCanvasWasActive)
        {
            GameManager.Instance.pauseCanvas.SetActive(true);
        }
        
    }
    
    /// <summary>
    /// Represents the structure of a save file.
    /// </summary>
    [Serializable]
    public class SaveFileData
    {
        /// <summary>
        /// Save name
        /// </summary>
        public string saveName;
        
        /// <summary>
        /// Timestamp of when the save was created
        /// </summary>
        public string timestamp;
        
        /// <summary>
        /// The actual game data
        /// </summary>
        public string data; 
        
        /// <summary>
        /// Dictionary to hold scene dataS
        /// </summary>
        public Dictionary<string, string> sceneDataMap = new();
    }
    
    /// <summary>
    /// Holds information about a save file for UI display.
    /// </summary>
    public class SaveInfo
    {
        /// <summary>
        /// Save folder name
        /// </summary>
        public string saveFolderName; 
        
        /// <summary>
        /// Save name
        /// </summary>
        public string saveName;     
        
        /// <summary>
        /// timestamp of when the save was created
        /// </summary>
        public string timestamp;    
        
        /// <summary>
        /// Path to the thumbnail image
        /// </summary>
        public string thumbnailPath;  
    }
    
    /// <summary>
    /// Loads a specific game save by folder name.
    /// </summary>
    public void LoadGame(string saveFolderName)
    {
        var saveFolderPath = Path.Combine(_saveDirectory, saveFolderName);
        var jsonFilePath = Path.Combine(saveFolderPath, "save.json");

        if (File.Exists(jsonFilePath))
        {
            //var json = File.ReadAllText(jsonFilePath);
            var json = EnchantmentTableCipher.LoadAndDecryptJson(jsonFilePath);
            var saveFile = JsonUtility.FromJson<SaveFileData>(json); 
            SaveManager.Instance.jsonData = saveFile.data;
            Debug.Log($"Loaded save: {saveFolderName}");

            StartCoroutine(WaitToLoad());
        }
        else
        {
            Debug.LogError($"Save file missing in folder: {saveFolderName}");
        }
    }

    /// <summary>
    /// Loads the latest save automatically.
    /// </summary>
    public void LoadLatestGame()
    {
        Debug.Log("Loading latest save...");
        // Get the latest save file
        var saveList = GetSaveList();
        
        // If there are save files
        if (saveList.Count > 0)
        {
            // Set the latest save file
            _saveFileName = saveList[0].saveFolderName;
            GameManager.Instance.Play(_saveFileName);
        }
        // If there are no save files
        else {
            // Show the main save menu
            var mainsavemenu = FindObjectOfType<MainSaveMenu>(true);
            if (mainsavemenu != null)
            {
                mainsavemenu.gameObject.SetActive(true);
                mainsavemenu.loadingCutscene.SetActive(false);
                mainsavemenu.gameTitle.SetActive(false);
                mainsavemenu.mainMenuPanel.SetActive(false);
            }
            Debug.LogWarning("No save files found!");
        }
    }
    
    /// <summary>
    /// Returns a list of save files for UI display.
    /// </summary>
    public List<SaveInfo> GetSaveList()
    {
        var saveList = new List<SaveInfo>();
        var saveFolders = Directory.GetDirectories(_saveDirectory);

        foreach (var folder in saveFolders)
        {
            var jsonFilePath = Path.Combine(folder, "save.json");
            var thumbnailPath = Path.Combine(folder, "thumbnail.png");

            if (File.Exists(jsonFilePath))
            {
                //var json = File.ReadAllText(jsonFilePath);
                var json = EnchantmentTableCipher.LoadAndDecryptJson(jsonFilePath);
                var saveData = JsonUtility.FromJson<SaveFileData>(json);

                saveList.Add(new SaveInfo
                {
                    saveFolderName = Path.GetFileName(folder), // Just the folder name
                    saveName = saveData.saveName,
                    timestamp = saveData.timestamp,
                    thumbnailPath = File.Exists(thumbnailPath) ? thumbnailPath : null
                });
            }
        }

        // Sort saves by newest first
        saveList.Sort((a, b) => string.Compare(b.timestamp, a.timestamp, StringComparison.Ordinal));

        return saveList;
    }
    
    /// <summary>
    /// Waits for the end of the frame before loading the game. 
    /// </summary>
    /// <returns></returns>
    private IEnumerator WaitToLoad()
    {
        yield return new WaitForEndOfFrame();
        SaveManager.Instance.LoadGame();
    }
}
