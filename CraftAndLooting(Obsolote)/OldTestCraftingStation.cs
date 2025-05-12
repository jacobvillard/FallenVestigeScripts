using System.Collections.Generic;
using Inventory;
using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Contains the crafting recipe data [Obsolete]
/// </summary>
public struct CraftingRecipe
{
    // TODO: [RenameVariables]
    /// <summary>
    /// Materials required to craft the item
    /// </summary>
    public Dictionary<string, int> requiredMaterials;
    
    /// <summary>
    /// The amount needed
    /// </summary>
    public int quantity;
}

/// <summary>
/// Handles the crafting station [Obsolete]
/// </summary>
public class OldTestCraftingStation : MonoBehaviour, IInteractable
{
    // TODO: [RenameVariables]
    [SerializeField] private Item stoneArrow;
    [SerializeField] private Item spear;
    [SerializeField] private Item molitov;
    [SerializeField] private Item nailBomb;
    [SerializeField] private Item barbedWire;
    [SerializeField] private Item bandages;
    [SerializeField] private Item selectedItem;
    
    [SerializeField] private string stone;
    [SerializeField] private string wood;
    [SerializeField] private string bottle;
    [SerializeField] private string cloth;
    [SerializeField] private string scrapMetal;
    [SerializeField] private string gunPowder;
    [SerializeField] private string cream;
    
    [SerializeField] private int stoneAmount;
    [SerializeField] private int woodAmount;
    [SerializeField] private int bottleAmount;
    [SerializeField] private int clothAmount;
    [SerializeField] private int scrapMetalAmount;
    [SerializeField] private int gunPowderAmount;
    [SerializeField] private int creamAmount;
    
     private Dictionary<Item, CraftingRecipe> craftingRecipes = new Dictionary<Item, CraftingRecipe>();
    
     /// <summary>
     /// Add the crafting recipes to the dictionary
     /// </summary>
     private void Start()
     {
         // Adds the arrow recipe
         AddCraftingRecipe(stoneArrow, new CraftingRecipe
         {
             requiredMaterials = new Dictionary<string, int>()
             {
                 { wood, 1 },  
                 { stone, 1 }  
             },
             quantity = 2 
         });
         
         // Adds the spear recipe
         AddCraftingRecipe(spear, new CraftingRecipe
         {
             requiredMaterials = new Dictionary<string, int>
             {
                 { wood, 4 },  
                 { stone, 2 }    
             },
             quantity = 1 
         });
        
         // Adds the molotov recipe
         AddCraftingRecipe(molitov, new CraftingRecipe
         {
             requiredMaterials = new Dictionary<string, int>
             {
                 { bottle, 1},  
                 { cloth, 1 }  
             },
             quantity = 1 
         });
         
         // Adds the nail bomb recipe
         AddCraftingRecipe(nailBomb, new CraftingRecipe
         {
             requiredMaterials = new Dictionary<string, int>
             {
                 { scrapMetal, 5 },  
                 { cloth, 4 } , 
                 { gunPowder, 5 } 
             },
             quantity = 2
         });
         
         // Adds the barbed wire recipe
         AddCraftingRecipe(barbedWire, new CraftingRecipe
         {
             requiredMaterials = new Dictionary<string, int>
             {
                 { scrapMetal, 5 },  
               
             },
             quantity = 1
         });
         
         // Adds the bandages recipe
         AddCraftingRecipe(bandages, new CraftingRecipe
         {
             requiredMaterials = new Dictionary<string, int>
             {
                 { cloth, 5 }, 
                 { cream, 5 }, 
                
             },
             quantity = 1
         });
     }

     /// <summary>
     /// Handles the actual addition of the crafting recipe to the dictionary
     /// </summary>
     /// <param name="item">The item that is ebing crafted</param>
     /// <param name="recipe">The recipe for the item to be crafted</param>
     private void AddCraftingRecipe(Item item, CraftingRecipe recipe)
     {
         if (!craftingRecipes.ContainsKey(item)) // Check if the item already exists
         {
             craftingRecipes.Add(item, recipe); // Only add if the key doesn't exist
         }
         else
         {
             Debug.LogWarning($"Crafting recipe for {item.name} already exists.");
         }
     } 
     
     /// <summary>
     /// On Interaction craft the item
     /// </summary>
     public void Interact()
     {
         CraftItem(selectedItem);
     }

     /// <summary>
     /// Crafts the item
     /// </summary>
     /// <param name="itemToCraft">The item to be crafted</param>
     private void CraftItem(Item itemToCraft)
     {
         if (craftingRecipes.ContainsKey(itemToCraft))
         {
             CraftingRecipe recipe = craftingRecipes[itemToCraft];
             
             bool hasEnoughMaterials = true;

             // Check if the player has enough materials
             foreach (var material in recipe.requiredMaterials)
             {
                 var requiredMaterialKey = material.Key;
                 var requiredAmount = material.Value;
                 
                 var playerAmount = GetPlayerMaterialAmount(requiredMaterialKey);
                 
                 if (playerAmount < requiredAmount)
                 {
                     hasEnoughMaterials = false;
                     break; 
                 }
             }

             // If the player has enough materials, subtract them and add the crafted item
             if (hasEnoughMaterials)
             {
                 foreach (var material in recipe.requiredMaterials)
                 {
                     var requiredMaterialKey = material.Key;
                     var requiredAmount = material.Value;
                
                     SubtractMaterial(requiredMaterialKey, requiredAmount);
                 }
                 int quantityToAdd = recipe.quantity;
                 InventoryManager.Instance.AddItem(selectedItem, quantityToAdd, -1);
             }
             // Otherwise notify the player
             else
             {
                 // Notify the player that they don't have enough materials
                 var missingMaterials = GetMissingMaterialsInfo(recipe);
                 var playerMaterials = GetPlayerMaterialsInfo(recipe);

                 Debug.Log("Not enough materials to craft " + itemToCraft.name);
                 Debug.Log("Player has: " + playerMaterials);
                 Debug.Log("Missing: " + missingMaterials);
             }
         }
         else
         {
             Debug.Log("No crafting recipe found for " + itemToCraft.name);
         }
     }
     
     /// <summary>
     /// Gets the player materials
     /// </summary>
     /// <param name="materialKey">The material</param>
     /// <returns></returns>
     private int GetPlayerMaterialAmount(string materialKey)
     {
         Debug.Log("Gunpowder amount: " + gunPowderAmount);
         switch (materialKey)
         {
             case "stone":
                 return stoneAmount;
             case "wood":
                 return woodAmount;
             case "bottle":
                 return bottleAmount;
             case "cloth":
                 return clothAmount;
             case "scrapMetal":
                 return scrapMetalAmount;
             case "gunPowder":
                 Debug.Log("Gunpowder amount: " + gunPowderAmount);
                 return gunPowderAmount;
             case "cream":
                 return creamAmount;
             default:
                 return 0;
         }
     }
     
     /// <summary>
     /// Remove the material from the player
     /// </summary>
     /// <param name="materialKey">The material</param>
     /// <param name="amount">The amount to be removed</param>
     private void SubtractMaterial(string materialKey, int amount)
     {
         switch (materialKey)
         {
             case "stone":
                 stoneAmount -= amount;
                 break;
             case "wood":
                 woodAmount -= amount;
                 break;
             case "bottle":
                 bottleAmount -= amount;
                 break;
             case "cloth":
                 clothAmount -= amount;
                 break;
             case "scrapMetal":
                 scrapMetalAmount -= amount;
                 break;
             case "gunPowder":
                 gunPowderAmount -= amount;
                 break;
             case "cream":
                 creamAmount -= amount;
                 break;
             default:
                 Debug.LogWarning("Material not recognised: " + materialKey);
                 break;
         }
     }

     /// <summary>
     /// Get the info about the player materials
     /// </summary>
     /// <param name="recipe">The crafting recipe</param>
     /// <returns>The amount of player materials</returns>
     private string GetPlayerMaterialsInfo(CraftingRecipe recipe)
     {
         List<string> playerMaterials = new List<string>();

         foreach (var material in recipe.requiredMaterials)
         {
             var materialKey = material.Key;
             var playerAmount = GetPlayerMaterialAmount(materialKey);
             playerMaterials.Add($"{materialKey}: {playerAmount}");
         }

         return string.Join(", ", playerMaterials);
     }
     
     /// <summary>
     /// Get info about the missing materials
     /// </summary>
     /// <param name="recipe">The crafting recipe</param>
     /// <returns>The amount of missing materials</returns>
     private string GetMissingMaterialsInfo(CraftingRecipe recipe)
     {
         List<string> missingMaterials = new List<string>();

         foreach (var material in recipe.requiredMaterials)
         {
             var requiredMaterialKey = material.Key;
             var requiredAmount = material.Value;

             var playerAmount = GetPlayerMaterialAmount(requiredMaterialKey);

             if (playerAmount < requiredAmount)
             {
                 var missingAmount = requiredAmount - playerAmount;
                 missingMaterials.Add($"{requiredMaterialKey}: {missingAmount}");
             }
         }

         return string.Join(", ", missingMaterials);
     }
}



     
     
 

