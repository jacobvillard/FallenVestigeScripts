using System;
using System.Collections.Generic;
using System.IO;
using Inventory;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// A developer tool for debugging and testing the game.
/// </summary>
public class DevTool : MonoBehaviour
{
    /// <summary>
    /// The debug info text
    /// </summary>
    public Text debugInfoText;
    
    /// <summary>
    /// The buttons for killing the player and sending reports
    /// </summary>
    public Button killButton, sendReportButton;
    
    /// <summary>
    /// The dropdown for the teleport list
    /// </summary>
    public Dropdown teleportDropdown;
    
    /// <summary>
    /// Input field for description
    /// </summary>
    public Text descriptionInputField;
    
    //Variables to track data
    private float _gameStartTime;
    private float _nonPausedTime;
    private bool _isPaused;
    
    //Player reference
    private Health _player;
    
    /// <summary>
    /// List of teleport locations
    /// </summary>
    public List<Transform> tpLocations = new();
    
    //List of log messages
    private List<string> _logMessages = new();

    //Dev tools
    [SerializeReference] private GameObject devTools;
    
    /// <summary>
    /// Subscribe to log messages when the script is enabled.
    /// </summary>
    private void OnEnable() {
        //Subscribe to log messages
        Application.logMessageReceived += HandleLog;
    }
    
    /// <summary>
    /// Unsubscribe from log messages when the script is disabled.
    /// </summary>
    private void OnDisable() {
        // Unsubscribe to log messages
        Application.logMessageReceived -= HandleLog;
    }
    
    /// <summary>
    /// Handle log messages
    /// </summary>
    /// <param name="logString">The string of the log</param>
    /// <param name="stackTrace">The stackTrace string</param>
    /// <param name="type">The type of log</param>
    private void HandleLog(string logString, string stackTrace, LogType type) {
        //Build the log entry
        var logEntry = $"[{type}] {logString}\n{stackTrace}";
        
        //Add the log entry to the list
        _logMessages.Add(logEntry);
    }

    /// <summary>
    /// Grab components and setup the dev tool
    /// </summary>
    private void Start()
    {
        //Initialize vars
        _gameStartTime = Time.realtimeSinceStartup;
        _nonPausedTime = 0f;
        _player = GameManager.Instance.player.GetComponent<Health>();

        //Assign buttons
        killButton.onClick.AddListener(SelfKill);
        sendReportButton.onClick.AddListener(LogReport);
        
        // Populate the teleport dropdown with the Transform names
        PopulateTeleportDropdown();

        // Assign the teleport function to the dropdown selection
        teleportDropdown.onValueChanged.AddListener(delegate { TeleportToSelectedLocation(); });
    }

    /// <summary>
    /// Check for input and update the non-paused time, running the relevant functions
    /// </summary>
    private void Update() {
        if (Time.timeScale > 0f) {
            _nonPausedTime += Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.Delete)) {
            InventoryManager.Instance.AddXP(25);
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            //var testDamage = GameManager.Instance.player.GetComponent<PlayerDamageBehaviour>();
            var playerHealth = GameManager.Instance.player.GetComponent<Health>();
            playerHealth.Damage(20f, Vector3.zero);
        }
        
        //Display debug information
        DisplayDebugInfo();
        
        //Toggle dev tools
        if(Input.GetKeyDown(KeyCode.F1)) {
            devTools.SetActive(!devTools.activeSelf);
            if (devTools.activeSelf) {//Unlock cursor
                GameManager.Instance.SetCursorState(CursorLockMode.Confined, true);
            }
            else {
                GameManager.Instance.SetCursorState(CursorLockMode.Locked, false);
            }
        }
    }

    /// <summary>
    /// Displays debug information on the screen.
    /// </summary>
    private void DisplayDebugInfo() {
        //Get player world position
        var playerPos = _player.transform.position;

        //Build the debug info string
        var debugInfo = "";
        debugInfo += $"FPS: {1 / Time.deltaTime:F1}\n";//Calculate FPS
        debugInfo += $"OS: {SystemInfo.operatingSystem}\n";
        debugInfo += $"GPU Memory: {SystemInfo.graphicsMemorySize} MB\n";
#if UNITY_EDITOR
        debugInfo += $"Poly Count: {UnityEditor.UnityStats.triangles}\n";//Get poly count
        debugInfo += $"Draw Calls: {UnityEditor.UnityStats.drawCalls}\n";
#endif
        debugInfo += $"Resolution: {Screen.currentResolution.width}x{Screen.currentResolution.height} @ {Screen.currentResolution.refreshRate}Hz\n";
        debugInfo += $"Active Scene: {SceneManager.GetActiveScene().name}\n";
        debugInfo += $"Player Position: X: {playerPos.x:F2} Y: {playerPos.y:F2} Z: {playerPos.z:F2}\n";//Get player position
        debugInfo += $"Player Health: {_player.CurrentHealth}\n"; //Get player health
        debugInfo += $"Game Version: {Application.version}\n";//Get game version
        debugInfo += $"Total Runtime: {Time.realtimeSinceStartup - _gameStartTime:F2}s\n"; //Get total runtime
        debugInfo += $"Non-Paused Time: {_nonPausedTime:F2}s\n";//Get non-paused time

        //Set the debug info text in UI
        debugInfoText.text = debugInfo;
    }
    
    /// <summary>
    /// Populates the teleport dropdown with the names of the Transform locations.
    /// </summary>
    private void PopulateTeleportDropdown()
    {
        // lear existing options
        teleportDropdown.ClearOptions();

        //Create a list of options from TpLocations' names
        var locationNames = new List<string>();
        foreach (var location in tpLocations) {
            locationNames.Add(location.name); //Add the Transform name
        }

        //Add the list of names to the dropdown
        teleportDropdown.AddOptions(locationNames);
    }

    /// <summary>
    /// Teleports the player to the selected location based on the dropdown value.
    /// </summary>
    private void TeleportToSelectedLocation() {
        //Get the selected index from the dropdown
        var selectedIndex = teleportDropdown.value;

        //Ensure the index is valid
        if (selectedIndex >= 0 && selectedIndex < tpLocations.Count) {
            //Teleport the player to the selected Transform's position
            TeleportPlayer(tpLocations[selectedIndex].position);
        }
    }

    /// <summary>
    /// Teleports the player to a specific location.
    /// </summary>
    private void TeleportPlayer(Vector3 location) {
        //Get the player's CharacterController
        var characterController = _player.GetComponent<CharacterController>();
        
        //Disable the CharacterController to prevent physics issues
        characterController.enabled = false;
        
        //Set the player's position to the specified location
        _player.transform.position = location;
        
        //Re-enable the CharacterController
        characterController.enabled = true;
        
        //Log the teleport
        Debug.Log($"Player teleported to {location}");
    }

    /// <summary>
    /// Self kill
    /// </summary>
    private void SelfKill() {
        //Damage the player with a large amount to kill them
        _player.Damage(100000000, Vector3.zero);  
        
        //Log the kill
        Debug.Log("Player killed.");
    }
    

    /// <summary>
    /// Logs the current debug info to a report file.
    /// </summary>
    private void LogReport() {
        //Get the path to the persistent data directory
        var path = Application.persistentDataPath + "/DebugReport.txt";
        
        //Write the debug info to the file
        using (var writer = new StreamWriter(path, true)) {
            writer.WriteLine("---- Debug Report ----");//Write the report header
            writer.WriteLine(debugInfoText.text);//Write the debug info
            writer.WriteLine($"Logged at: {System.DateTime.Now}\n");//Log the time
            
            
            writer.WriteLine("\n---- Console Logs ----");
            foreach (var logMessage in _logMessages) {//Write the log messages
                writer.WriteLine(logMessage);
            }
        }
        
        //Log the report path
        Debug.Log("Report logged to " + path);

        //Send the log file via email
        SendLogFileViaEmail();
    }
    
    /// <summary>
    /// Sends the log file via email.
    /// </summary>
    private void SendLogFileViaEmail() {
        const string email = "fygpgame@gmail.com"; //Destination email address
        var subject = Uri.EscapeUriString("Game Debug Report");//Email subject
        var body = Uri.EscapeUriString("Please attach the log file located at:" + Application.persistentDataPath + "/DebugReport.txt" + "\n \n \n " + "Given info: \n" + descriptionInputField.text);//Email body

        //Check if the file exists
        var mailto = $"mailto:{email}?subject={subject}&body={body}";
        
        //Open the default email client with the log file attached
        Application.OpenURL(mailto);
        
        //Log the email
        Debug.Log("Opened mail client with the debug log.");
    }
}