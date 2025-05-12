using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Scriptable object to store keybindings
/// </summary>
[CreateAssetMenu(fileName = "New Item", menuName = "Input/Keybinding")]
public class InputSO : ScriptableObject
{
    /// <summary>
    /// Class to store keybinding information
    /// </summary>
    [Serializable]
    public class Keybinding
    {
        public string actionName;  // Keybind name     
        public KeyCode currentKey; // Current key
        public KeyCode defaultKey; // Default key
    }

    /// <summary>
    /// List of keybindings
    /// </summary>
    public List<Keybinding> keybindings = new ();

    /// <summary>
    /// Get the current key for an action
    /// </summary>
    /// <param name="actionName">The key we are looking for</param>
    /// <param name="keyToSet">The key we are setting used for returning default value if keybinding is not found</param>
    public KeyCode GetKeyForAction(string actionName , KeyCode keyToSet)
    {
        //For each keybinding in the list
        foreach (var binding in keybindings)
        {
            //If the action name is the same as the one we are looking for
            if (binding.actionName == actionName)
            {
                //Return the current key
                return binding.currentKey;
            }
                
        }
            
        //If the action name is not found, log an error
        Debug.LogError("Keybinding not found");
        
        //Returns the default key if the keybinding is not found
        return keyToSet;
    }
    
    /// <summary>
    /// returns the default key for an action
    /// </summary>
    /// <param name="actionName"></param>
    /// <returns></returns>
    public KeyCode GetDefaultKeyForAction(string actionName)
    {
        //For each keybinding in the list
        foreach (var binding in keybindings)
        {
            //If the action name is the same as the one we are looking for
            if (binding.actionName == actionName)
            {
                //Return the default key
                return binding.defaultKey;
            }
                
        }
            
        //If the action name is not found, log an error
        Debug.LogError("Keybinding not found");
        
        //Returns none if the keybinding is not found
        return KeyCode.None;
    }

    /// <summary>
    /// Update the key for an action at runtime
    /// </summary>
    public void UpdateKeyForAction(string actionName, KeyCode newKey)
    {
        //For each keybinding in the list
        foreach (var binding in keybindings)
        {
            //If the action name is the same as the one we are looking for
            if (binding.actionName == actionName)
            {
                //Update the current key
                binding.currentKey = newKey;
                return;
            }
        }
            
        //If the action name is not found, log an error
        Debug.LogError("Action not found");
            
    }
}