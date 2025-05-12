using Inventory;
using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Handles the loot interaction logic [Obsolete]
/// </summary>
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(ItemSpawner))]
[RequireComponent(typeof(LootInteractionSaveComponent))]
public class LootInteraction : MonoBehaviour, IInteractable
{
    private ItemSpawner _itemSpawner;
    
    /// <summary>
    /// Grabs the item spawner component
    /// </summary>
    private void Start()
    {
        _itemSpawner = GetComponent<ItemSpawner>();
    }
    
    /// <summary>
    /// On interaction grab the item spawner component if null and then spawn the item
    /// </summary>
    public void Interact()
    {
        if (_itemSpawner == null)
        {
            _itemSpawner = GetComponent<ItemSpawner>();
        }

        if (_itemSpawner != null)
        {
            _itemSpawner.SpawnItem();
        }
    }
}
