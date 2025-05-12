using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

/// <summary>
/// Manager for dropped items
/// </summary>
public class DroppedItemManager : Singleton<DroppedItemManager>
{
    /// <summary>
    /// Serialized field for the items that have been dorpped
    /// </summary>
    public List<DroppedItemData> droppedItemDataList = new(); // List of all dropped items
    [SerializeField] private List<Item> items = new List<Item>(); // List of all so items
        
    [System.Serializable]
    public class DroppedItemData
    {
        public string itemName;// The item prefab
        public GameObject itemPrefab; // The item prefab
        public Vector3 position;     // Position in the world
        public Quaternion rotation;  // Rotation in the world
    }
    
    /// <summary>
    /// Gets the item from the list of items
    /// </summary>
    /// <param name="itemName"></param>
    /// <returns></returns>
    private Item GetItem(string itemName)
    {
        foreach (var item in items)
        {
            if(item == null)
            {
                Debug.LogError("Item is null");
                continue;
            }
            if (item.name == itemName)
            {
                return item;
            }
        }

        return null;
    }

    /// <summary>
    /// Loads the items from the list of dropped items
    /// </summary>
    [Button]
    public void LoadItems() {
        foreach (var data in Instance.droppedItemDataList)
        {
            var item = Instance.GetItem(data.itemName);
            if (item == null)
            {
                Debug.LogError("Item not found: " + data.itemName);
                continue;
            }
            var itemGO = Instantiate(item.pickupPrefab, data.position, data.rotation);
            
            itemGO.name = item.name;
            itemGO.transform.SetParent(null);
        }
    }
}
