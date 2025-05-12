using System;
using System.Collections;
using System.Collections.Generic;
using Interactables;
using SaveSystem.NewSaveScripts;
using Sirenix.OdinInspector;
using UnityEngine;

/// <summary>
/// This script is used to save the data items dropped by the player
/// </summary>
public class DroppedItemManagerSaveComponent : BaseSaveComponent
{
    /// <summary>
    /// Contains the save data
    /// </summary>
    [SerializeField]
    private ItemSaveData myData = new();     
        
    /// <summary>
    /// Loads the save data from a string
    /// </summary>
    /// <param name="String"></param>
    public override void LoadSaveDataFromString(string String) {
        Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
        myData = JsonUtility.FromJson<ItemSaveData>(String);   
        LoadSaveData();
    }
        
    /// <summary>
    /// Loads the save data from the save data container
    /// </summary>
    [Button]
    public void LoadSaveData() 
    {
        DroppedItemManager.Instance.droppedItemDataList = myData.droppedItemDataList;
        DroppedItemManager.Instance.LoadItems() ;
        
    }
    
    /// <summary>
    /// Saves the data about myself 
    /// </summary>
    [Button]
    public override void SaveDataAboutMyself()
    {
        List<DroppedItemManager.DroppedItemData> droppedItemDataList = new();
        var droppedItems = FindObjectsOfType<DroppedItemSaveComponent>();
        droppedItemDataList.Clear();
        foreach (var item in droppedItems) {
            DroppedItemManager.DroppedItemData data = new ();
            var _interactableItem = item.GetComponent<ItemInteraction>();
            if (_interactableItem == null)
            {
                Debug.LogError("ItemInteraction not found on " + item.name);
                continue;
            }
            if(_interactableItem.itemData == null)
            {
                Debug.LogError("ItemData not found on " + item.name);
                continue;
            }
            
            data.itemName = _interactableItem.itemData.name;
            data.position = item.transform.position;
            data.rotation = item.transform.rotation;
            droppedItemDataList.Add(data);
        }
        myData.droppedItemDataList = droppedItemDataList;
        DroppedItemManager.Instance.droppedItemDataList = droppedItemDataList;
        
            
        //Add myself to the save manager
        SaveManager.Instance.AddSaveable(this);
            
        //Debug log
        Debug.Log("Saving " + ID);
    }
    

    
    /// <summary>
    /// The save data container
    /// </summary>
    [Serializable]
    private class ItemSaveData
    {
        /// <summary>
        /// List of all dropped items
        /// </summary>
        public List<DroppedItemManager.DroppedItemData> droppedItemDataList = new(); 
    }
    
    /// <summary>
    /// Returns the save data as a string
    /// </summary>
    /// <returns></returns>
    public override string GetSaveDataAsString()
    {
        SaveDataAboutMyself();
        Debug.Log("Returning data " + myData + " will be sent as " + JsonUtility.ToJson(myData));
        return JsonUtility.ToJson(myData);
    }
    
   

}
