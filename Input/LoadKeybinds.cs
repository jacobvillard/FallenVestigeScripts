using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Loads the keybinds from player prefs or resources
/// </summary>
public class LoadKeybinds : MonoBehaviour
{
    [SerializeField] private List<InputSO> inputSOs;
    
    /// <summary>
    /// Loads the keybindings with a fallback to resources
    /// </summary>
    private void Awake()
    {
        // Fallback for keybinds
        if (inputSOs.Count == 0) 
        {
            Debug.LogError("No KeybindsSO found, will attempt to load from Resources.");
            
 
            var loadedInputs = Resources.LoadAll<InputSO>("Inputs");
            if (loadedInputs.Length > 0)
            {
                inputSOs.AddRange(loadedInputs);
                Debug.Log($"Loaded {inputSOs.Count} InputSO files from Resources.");
            }
            else
            {
                Debug.LogError("No InputSOs found in Resources/InputSOs.");
            }
        }
        
        // Load keybindings from PlayerPrefs
        LoadKeybindings(inputSOs);
        
        // Refresh keybinds in the FileManager
        FileManager.Instance.Refreshkeybinds();
    }

    /// <summary>
    /// Loads the keybinds from PlayerPrefs
    /// </summary>
    /// <param name="inputSOs">The keybind to be loaded</param>
    private static void LoadKeybindings(List<InputSO> inputSOs)
    {
        foreach (var inputSo in inputSOs)
        {
            foreach (var keybind in inputSo.keybindings)
            {
                string key = $"Keybind_{keybind.actionName}";
                if (PlayerPrefs.HasKey(key))
                {
                    // The saved keybind
                    var savedKey = PlayerPrefs.GetString(key);
                    if (System.Enum.TryParse(savedKey, out KeyCode loadedKey))
                    {
                        // Assign the saved keybind
                        keybind.currentKey = loadedKey;
                    }
                }
            }
        }
        Debug.Log("Keybindings loaded from PlayerPrefs.");
    }
}
