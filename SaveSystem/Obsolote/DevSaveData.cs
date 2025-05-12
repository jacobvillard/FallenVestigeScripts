using System.IO;
using Environment;
using Managers;
using Managers.SingletonManagers;
using SaveSystem.NewSaveScripts;
using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>
/// a dev save data class that inherits from save data and is used to save the game when save data is not present (if loading from main scene/ in editor) [Obsolete]
/// </summary>
public class DevSaveData : SaveData
{
    /// <summary>
    /// Awake is called when the script instance is being loaded
    /// </summary>
    private void Awake()
    {
        if (SaveData.Instance != null)
        {
            Destroy(this);
        }
        saveDirectory = Application.persistentDataPath + "/saves/";
        Directory.CreateDirectory(saveDirectory);
    }
    
    /// <summary>
    /// Call event on start
    /// </summary>
    private void Start()
    {
        // TODO: CHECK THIS
        if (filemenu != null)
        {
            filemenu.OnFileChosen += SaveGame;
        }
    }
    /// <summary>
    /// saves game when the bridge is destroyed
    /// </summary>
    public void DevBridgeWentBust()
    {
        SaveGame();
    }
    
    /// <summary>
    /// saves the game
    /// </summary>
    private void SaveGame()
    {
        if (string.IsNullOrEmpty(fileName))
        {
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
            
            var json = JsonUtility.ToJson(saveData);
            Debug.Log("SaveGame ran saving " + json);
            File.WriteAllText(Path, json);
            
            Debug.Log("Saved to: " + Path);
            Debug.Log("Persistent Data Path: " + Application.persistentDataPath);
            Debug.Log("Persistent Data Path: " + Application.persistentDataPath);
            
            SaveManager.Instance.SaveGame();
        }
    }
}
