using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Handles the backpack logic, including the inventory and the UI.
/// </summary>
public class BackPack : Singleton<BackPack>
{
    [SerializeField] private List<TMP_Text> itemTexts;
    
    /// <summary>
    /// The key card inventory.
    /// </summary>
    public List<Item> keyCardInventory;
    
    /// <summary>
    /// Update the backpack UI
    /// </summary>
    private void Start()
    {
       UpdateBackPackUI();
    }

    /// <summary>
    /// Update the backpack UI
    /// </summary>
    private void OnEnable()
    {
        UpdateBackPackUI();
    }

    /// <summary>
    /// Updates the backpack UI
    /// </summary>
    private void UpdateBackPackUI()
    {
        // Set the backpack UI text to the amount of items in the backpack
        itemTexts[0].text = ResourceHolder.Instance.stoneAmount +" / "+ ResourceHolder.Instance.MaxstoneAmount;
        itemTexts[1].text = ResourceHolder.Instance.woodAmount +" / "+ ResourceHolder.Instance.MaxwoodAmount;
        itemTexts[2].text = ResourceHolder.Instance.bottleAmount +" / "+ ResourceHolder.Instance.MaxbottleAmount;
        itemTexts[3].text = ResourceHolder.Instance.clothAmount +" / "+ ResourceHolder.Instance.MaxclothAmount;
        itemTexts[4].text = ResourceHolder.Instance.scrapMetalAmount +" / "+ ResourceHolder.Instance.MaxscrapMetalAmount;
        itemTexts[5].text = ResourceHolder.Instance.gunPowderAmount +" / "+ ResourceHolder.Instance.MaxgunPowderAmount;
        itemTexts[6].text = ResourceHolder.Instance.creamAmount +" / "+ ResourceHolder.Instance.MaxcreamAmount;
        itemTexts[7].text = ResourceHolder.Instance.creamAmount +" / "+ ResourceHolder.Instance.MaxcreamAmount;
        itemTexts[8].text = ResourceHolder.Instance.creamAmount +" / "+ ResourceHolder.Instance.MaxcreamAmount;
    }
}
