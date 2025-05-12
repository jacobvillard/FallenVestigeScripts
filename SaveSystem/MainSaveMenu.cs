using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Managers.SingletonManagers;
using SaveSystem.NewSaveScripts;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Saving menu on the main menu
/// </summary>
public class MainSaveMenu : MonoBehaviour
{
    //[FormerlySerializedAs("MainMenuLoadMenu")] [SerializeField] private GameObject mainMenuLoadMenu;
    [FormerlySerializedAs("SaveFiles")] [SerializeField] private List<GameObject> saveFiles = new();
    [FormerlySerializedAs("SaveFile")] [SerializeField] private GameObject saveFile;
    [SerializeField] private TMP_Text deleting;
    [FormerlySerializedAs("SavesParent")] [SerializeField] private GameObject savesParent;
    [SerializeField] private int count;
    [SerializeField] private TMP_InputField fileNameInputField;
    [SerializeField] private DetermineFileName determineFileName;
    //[SerializeField] private GameObject panel;
    [SerializeField] private GameObject loadingimage;
    [FormerlySerializedAs("loadingCustscene")] [SerializeField] public GameObject loadingCutscene;
    [SerializeField] private TMP_Text prefabFileName;
    [SerializeField] private TMP_Text prefabDate;
    private string _filepath;
    private string _saveDirectory;
    private string _nameForFile;
    private GameObject _newSaveFile;
    private DateTime _lastModifiedTime;
    private SaveData.SaveDataModel _saveDataModel;
    private string _filePath;
    private string _unqiueFileName;
    private Image _screenshot;
    
    /// <summary>
    /// The game title object
    /// </summary>
    public GameObject gameTitle;
    
    /// <summary>
    /// Main menu panel
    /// </summary>
    public GameObject mainMenuPanel;
    
    /// <summary>
    /// Background for the red text
    /// </summary>
    public GameObject redTextBackground;
    
    /// <summary>
    /// File name of the save file
    /// </summary>
    public string fileName;
    
    /// <summary>
    /// Flag to determine if we are in deletion mode
    /// </summary>
    public bool deletionMode;
    
    /// <summary>
    /// On start, we set the save directory and display the saves
    /// </summary>
    private void Start()
    {
        _saveDirectory = Path.Combine(Application.persistentDataPath, "Saves");
        DisplaySaves();
    }
    
    /// <summary>
    /// Toggles the deletion mode
    /// </summary>
    public void ToggleDeleteMode()
    {
        deletionMode = !deletionMode;
    }
  

   
    /// <summary>
    /// displays all the saves in the directory with the names and dates
    /// </summary>
    private void DisplaySaves()
    {
        if (Directory.Exists(_saveDirectory))
        {
            foreach (var saveFileGameobject in saveFiles)
            {
                Destroy(saveFileGameobject);
            }
            
            saveFiles.Clear();
            
            
            var saveFilesData = FileManager.Instance.GetSaveList();
            foreach (var saveFileData in saveFilesData)
            {
                // Create a new save file object
                _newSaveFile = Instantiate(saveFile, savesParent.transform);
                saveFiles.Add(_newSaveFile);
                
                // Set the text components
                var textComponents = _newSaveFile.GetComponentsInChildren<TMP_Text>();
                textComponents[0].text = saveFileData.saveFolderName;
                var parsedTime = DateTime.ParseExact(saveFileData.timestamp, "yyyy-MM-dd_HH-mm-ss", null);
                textComponents[1].text = "Last Played: " + parsedTime.ToString("dd-MM-yyyy HH:mm");;

                // Load thumbnail
                var imageComponents = _newSaveFile.GetComponentsInChildren<Image>();
                var sprite = LoadThumbnail(saveFileData.thumbnailPath);
                if(sprite != null)
                {
                    imageComponents[1].sprite = sprite;
                }
                else
                {
                    Debug.LogError("Failed to load thumbnail for save file: " + saveFileData.saveFolderName);
                }
                
                //Set the main menu as the mainSaveMenu in DetermineFileName
                var determineFileName = _newSaveFile.GetComponent<DetermineFileName>();
                determineFileName.mainSaveMenu = this;    
                
            }
        }
    }

    /// <summary>
    /// Deletes a save file.
    /// </summary>
    public void DeleteSave(string saveFolderName)
    {
        string saveFolderPath = Path.Combine(_saveDirectory, saveFolderName);

        if (Directory.Exists(saveFolderPath))
        {
            try
            {
                Directory.Delete(saveFolderPath, true);
                Debug.Log($"Deleted save: {saveFolderPath}");

                // Refresh save list
                DisplaySaves();
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to delete save {saveFolderName}: {e.Message}");
            }
        }
        else
        {
            Debug.LogError($"Save folder not found: {saveFolderPath}");
        }
    }

    /// <summary>
    /// Loads an image from the file path and sets it as a Sprite in a UI Image for the save file thumbnail.
    /// </summary>
    private Sprite LoadThumbnail(string filePath)
    {
        if (File.Exists(filePath))
        {
            var imageData = File.ReadAllBytes(filePath); // Read the image file
            var texture = new Texture2D(2, 2); // Create a blank texture
            if (texture.LoadImage(imageData)) // Load image data into texture
            {
                return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            }
            else
            {
                Debug.LogError("Failed to load image into Texture2D!");
            }
        }
        else
        {
            Debug.LogError("Thumbnail file not found: " + filePath);
        }
        
        return null;
    }

    /// <summary>
    /// sets the input field to active to create a save
    /// </summary>
    public void CreateASave()
    {
        fileNameInputField.gameObject.SetActive(true);
    }
    
    /// <summary>
    ///   sets the input field to inactive to cancel save creation
    /// </summary>
    public void CancelCreateSave()
    {
        fileNameInputField.gameObject.SetActive(false);
    }
    
    /// <summary>
    /// creates a save file
    /// </summary>
    public void CreateSave()
    {
        
        
        fileName = fileNameInputField.text.Trim();
        if (string.IsNullOrEmpty(fileName))
        {
            return;
        }
        var savefiles = FileManager.Instance.GetSaveList();
        foreach (var savefile in savefiles)
        {
            if(savefile.saveFolderName == fileName)
            {
                return;
            }
        }
        
        FileManager.Instance.CreateSaveFile(fileName);
        SaveManager.Instance.FirstTimeLoad = true;
        //gameTitle.SetActive(false);
        //mainMenuPanel.SetActive(false);
        fileNameInputField.gameObject.SetActive(false);
        redTextBackground.SetActive(false);
        loadingCutscene.SetActive(true);
        gameObject.SetActive(false);
        
        
        GameManager.Instance.Play(fileName);
    }

}
