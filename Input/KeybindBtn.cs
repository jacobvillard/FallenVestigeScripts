using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Handles the display and setting of keybinds.
/// </summary>
public class KeybindBtn : MonoBehaviour
{
    // TODO: [RenameVariables]
    
    /// <summary>
    /// The name of the keybind action
    /// </summary>
    public TextMeshProUGUI actionName;
    
    /// <summary>
    /// The name of the key being used
    /// </summary>
    public TextMeshProUGUI keyName;
    
    /// <summary>
    /// The keycode that we are setting to
    /// </summary>
    public KeyCode keyToSet;
    
    /// <summary>
    /// The inputSO that is being used
    /// </summary>
    public InputSO inputSo;
    
    private bool isListeningForKey = false;

    /// <summary>
    /// If not already listening for a key, start listening for a key press.
    /// </summary>
    public void StartListeningForKey()
    {
        if (!isListeningForKey)
        {
            isListeningForKey = true;
            keyName.text = "<color=yellow>Press any key...</color>"; // Highlight in yellow
            StartCoroutine(WaitForKeyPress());
        }
    }
    
    /// <summary>
    /// If listening for a key, on key press set the keyToSet to the pressed key.
    /// </summary>
    /// <returns>Enumerator that waits a single frame before continuing</returns>
    private IEnumerator WaitForKeyPress()
    {
        while (isListeningForKey)
        {
            foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
            {
                if (Input.GetKeyDown(key))
                {
                    keyToSet = key;
                    UpdateKeyText();
                    yield break;
                }
            }
            yield return null;
        }
    }

    /// <summary>
    /// Updates the key text to the pressed key
    /// </summary>
    private void UpdateKeyText()
    {
        keyName.text = $"<color=yellow>{keyToSet.ToString()}</color>"; 
        isListeningForKey = false;
    }
    
    /// <summary>
    /// Updates the inputSO key to the pressed key
    /// </summary>
    public void SetKey()
    {
        if(keyToSet == KeyCode.None)return;
        inputSo.UpdateKeyForAction(actionName.text, keyToSet);
        keyName.text = keyToSet.ToString();
    }
    
    /// <summary>
    /// Resets the inputSO key to the default key in the inputSO
    /// </summary>
    public void ResetKey()
    {
        keyToSet = inputSo.GetDefaultKeyForAction(actionName.text);
        SetKey();
    }
}
