using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;

/// <summary>
/// Handles the interaction with a crafting station [Obsolete]
/// </summary>
public class CraftingStation : MonoBehaviour,IInteractable
{
    // TODO: [RenameVariables]
    [SerializeField] private  GameObject CraftingUICodeObject;

    /// <summary>
    /// On interact enable the crafting UI
    /// </summary>
    public void Interact()
    {
        CraftingUICodeObject.SetActive(true);
        GameManager.Instance.CraftingOpened();
        CraftingUICode.Instance.CraftingTableGameObject = gameObject;
    }
}
