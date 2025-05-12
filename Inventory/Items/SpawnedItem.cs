using System.Collections;
using System.Collections.Generic;
using Inventory;
using UnityEngine;

/// <summary>
/// For spawned items
/// </summary>
public class SpawnedItem : MonoBehaviour
{
    public ItemSpawner itemSpawner; // Reference to the item spawner that spawned this item

    public bool destroyedByItemSpawner; // Flag to check if the item was destroyed by the item spawner


    /// <summary>
    /// On destroy, notify the item spawner that the item has been picked up
    /// </summary>
    void OnDestroy()
    {
        if (itemSpawner != null && !destroyedByItemSpawner)
        {
            itemSpawner.ItemPickedUp(gameObject);
        }
    }
}
