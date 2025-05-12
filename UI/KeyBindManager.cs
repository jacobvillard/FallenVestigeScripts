using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Manages the key bindings for the game.
/// </summary>
public class KeyBindManager : MonoBehaviour
{
    // TODO: [RenameVariables]
    
    /// <summary>
    /// The inputSO of the key bind
    /// </summary>
    [Header("KeybindsSO")]
    public List<InputSO> _inputSo = new();
    
    /// <summary>
    /// The prefab of the keybind button
    /// </summary>
    public GameObject keybindBtnPrefab;
    
    /// <summary>
    /// List of the keybind prefabs
    /// </summary>
    public List<GameObject> _keybindPrefabs = new();
    
    
    /// <summary>
    /// Handles the loading of the keybinds
    /// </summary>
    private void Start()
    {
        if (_inputSo.Count == 0) 
        {
            Debug.LogError("No KeybindsSO found, will attempt to load from Resources.");
            
            var loadedInputs = Resources.LoadAll<InputSO>("Inputs");
            if (loadedInputs.Length > 0)
            {
                _inputSo.AddRange(loadedInputs);
                Debug.Log($"Loaded {_inputSo.Count} InputSO files from Resources.");
            }
            else
            {
                Debug.LogError("No InputSOs found in Resources/InputSOs.");
            }
        }
    }

    /// <summary>
    /// Add buttons for every keybind
    /// </summary>
    private void OnEnable()
    {
        foreach (var inputSo in _inputSo) 
        {
            foreach (var keybind in inputSo.keybindings)
            {
                var keybindBtn = Instantiate(keybindBtnPrefab, transform);
                keybindBtn.GetComponent<KeybindBtn>().actionName.text = keybind.actionName;
                keybindBtn.GetComponent<KeybindBtn>().keyName.text = keybind.currentKey.ToString();
                keybindBtn.GetComponent<KeybindBtn>().inputSo = inputSo;
                
                _keybindPrefabs.Add(keybindBtn);
            }    
        }
    }
    
    /// <summary>
    /// On disable delete the keybind prefabs and clear the list
    /// </summary>
    private void OnDisable()
    {
        foreach (var keybindPrefab in _keybindPrefabs.ToList()) 
        {
            Destroy(keybindPrefab);
            _keybindPrefabs.Clear();
        }
    }
    
    /// <summary>
    /// Save the keybinds on save, refreshing the bindings and saving to player prefs
    /// </summary>
    public void SaveKeybindings()
    {
        foreach (var keybindPrefab in _keybindPrefabs) 
        {
            var keyBindBtn = keybindPrefab.GetComponent<KeybindBtn>();
            keyBindBtn.SetKey();
        }

        RefreshKeybindings();
        SaveToPlayerPrefs();
    }
    
    /// <summary>
    /// Reset the keybindings to the default values
    /// </summary>
    public void ResetKeybindings()
    {
        foreach (var keybindPrefab in _keybindPrefabs) 
        {
            var keyBindBtn = keybindPrefab.GetComponent<KeybindBtn>();
            keyBindBtn.ResetKey();
        }
    }
    
    /// <summary>
    /// Refresh the keybindings in the file manager
    /// </summary>
    private void RefreshKeybindings()
    {
        FileManager.Instance.Refreshkeybinds();
    }
    
    /// <summary>
    /// Save the keybinds to player prefs
    /// </summary>
    private void SaveToPlayerPrefs()
    {
        foreach (var inputSo in _inputSo)
        {
            foreach (var keybind in inputSo.keybindings)
            {
                var key = $"Keybind_{keybind.actionName}";
                PlayerPrefs.SetString(key, keybind.currentKey.ToString()); // Save key as string
            }
        }

        PlayerPrefs.Save();
        Debug.Log("Keybindings saved to PlayerPrefs.");
    }
}
