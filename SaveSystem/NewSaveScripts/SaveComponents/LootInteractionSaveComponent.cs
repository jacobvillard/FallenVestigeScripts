using System;
using System.Collections;
using System.Collections.Generic;
using Inventory;
using SaveSystem.NewSaveScripts;
using Sirenix.OdinInspector;
using UnityEngine;

/// <summary>
/// Handles the saving and loading of the LootInteraction component [Obsolete]
/// </summary>
public class LootInteractionSaveComponent : BaseSaveComponent
{
    // TODO: [RenameVariables]
    private ItemSpawner ItemSpawner;
    private LootInteraction LootInteraction;
        
    /// <summary>
    /// Contains the save data
    /// </summary>
    [SerializeField]
    private LootSaveData myData = new();
    
    /// <summary>
    /// Grabs the item spawner and loot interaction component
    /// </summary>
    private void Start()
    {
        Inventory.ItemSpawner ItemSpawner = gameObject.GetComponent<ItemSpawner>();
        LootInteraction = gameObject.GetComponent<LootInteraction>();
    }
    
    /// <summary>
    /// Loads the save data from a string
    /// </summary>
    /// <param name="String">The string to load the json data</param>
    public override void LoadSaveDataFromString(string String) 
    {
        Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
        myData = JsonUtility.FromJson<LootSaveData>(String);   
        LoadSaveData();
    }
    
    /// <summary>
    /// Loads the save data
    /// </summary>
    [Button]
    public void LoadSaveData()
    {
        // Grabs the item spawner component
        if (ItemSpawner == null)
        {
            ItemSpawner = gameObject.GetComponent<ItemSpawner>();
        }
        
        // Renable the spawner 
        if (ItemSpawner.spawnOnInteraction && !myData.isEnabled) {
            ItemSpawner.Invoke(nameof(ItemSpawner.ReenableSpawners), ItemSpawner.timeToRespawn);
        }
    }
    
    /// <summary>
    /// Saves the data about myself 
    /// </summary>
    [Button]
    public override void SaveDataAboutMyself()
    {
        if (LootInteraction == null)
        {
            LootInteraction = gameObject.GetComponent<LootInteraction>();
        }
        
        if (LootInteraction == null)
        {
            myData.isEnabled = false;
        }
        else
        {
            myData.isEnabled = true;
        }
        
        //Add myself to the save manager
        SaveManager.Instance.AddSaveable(this);
           
        //Debug log
        Debug.Log("Saving " + ID);
    }
    
    /// <summary>
    /// The save data container
    /// </summary>
    [Serializable]
    private class LootSaveData
    {
        public bool isEnabled = true;
    }
    
    /// <summary>
    /// Returns the save data as a string
    /// </summary>
    /// <returns>The json save data as a string</returns>
    public override string GetSaveDataAsString()
    {
        SaveDataAboutMyself();
        Debug.Log("Returning data " + myData + " will be sent as " + JsonUtility.ToJson(myData));
        return JsonUtility.ToJson(myData);
    }
}
