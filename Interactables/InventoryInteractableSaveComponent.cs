using System;
using Inventory.Items;
using SaveSystem.NewSaveScripts;
using Sirenix.OdinInspector;
using UnityEngine;

/// <summary>
/// Handles the saving and loading of the InventoryInteractable component
/// </summary>
public class InventoryInteractableSaveComponent : BaseSaveComponent { 
    private InventoryInteractable _interactable;

    /// <summary>
    /// Contains the save data
    /// </summary>
    [SerializeField]
    private InteractableLogSaveData myData = new();
        
    private new void Awake()
    {
        base.Awake();
        //Get the interactable log component
        _interactable = GetComponent<InventoryInteractable>();
    }
        
    /// <summary>
    /// Loads the save data from a string
    /// </summary>
    /// <param name="String">The string to load the json data from</param>
    public override void LoadSaveDataFromString(string String) {
        Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
        myData = JsonUtility.FromJson<InteractableLogSaveData>(String);
        
        LoadSaveData();
    }
    
    /// <summary>
    /// Loads the save data
    /// </summary>
    [Button]
    public void LoadSaveData() 
    {
        if (myData.hasBeenPickedUp) 
        {
            _interactable.hasBeenPickedUp = true;
            _interactable.DisableMesh();
        }
    }

    /// <summary>
    /// Saves the data about myself
    /// </summary>
    [Button]
    public override void SaveDataAboutMyself()
    {
        // APPLY
        myData.hasBeenPickedUp = _interactable.hasBeenPickedUp;
        //Add myself to the save manager
        SaveManager.Instance.AddSaveable(this);
        
        //Debug log
        Debug.Log("Saving " + ID);
    }

    /// <summary>
    /// The save data container
    /// </summary>
    [Serializable]
    private class InteractableLogSaveData
    {
        public bool hasBeenPickedUp;
    }
        
    /// <summary>
    /// Returns the save data as a string
    /// </summary>
    /// <returns>The save data as a string from the json data</returns>
    public override string GetSaveDataAsString()
    {
        SaveDataAboutMyself();
        Debug.Log("Returning data " + myData + " will be sent as " + JsonUtility.ToJson(myData));
        return JsonUtility.ToJson(myData);
    }
}
