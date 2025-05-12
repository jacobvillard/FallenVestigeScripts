using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Inventory;
using Managers.SingletonManagers;
using TMPro;

/// <summary>
/// Handles the crafting UI [Obsolete]
/// </summary>
public class CraftingUICode : Singleton<CraftingUICode>
{
    // TODO: [RenameVariables]
    [SerializeField] private Item stoneArrow;
    [SerializeField] private Item spear;
    [SerializeField] private Item molotov;
    [SerializeField] private Item nailBomb;
    [SerializeField] private Item barbedWire;
    [SerializeField] private Item bandages;
    [SerializeField] private Item selectedItem;
   
    /// <summary>
    /// The material parent
    /// </summary>
    public GameObject materialDisplayParent;
    
    /// <summary>
    /// The material prefab
    /// </summary>
    public GameObject materialDisplayPrefab;
    
    [SerializeField] private GameObject CraftingUIParent;
    
    [SerializeField] private string stone;
    [SerializeField] private string wood;
    [SerializeField] private string bottle;
    [SerializeField] private string cloth;
    [SerializeField] private string scrapMetal;
    [SerializeField] private string gunPowder;
    [SerializeField] private string cream;
    
    [SerializeField] private List<Sprite> CraftedItemImages;
    [SerializeField] private List<string> itemDescriptions;
    [SerializeField] private List<Sprite> materialImages;
    [SerializeField] private List<Sprite> MaterialAmount;
  
    [SerializeField] private Image currentCraftingSpriteObject;
    
    [SerializeField] private TMP_Text currentCraftingDescription;
    [SerializeField] private TMP_Text currentCraftingName;
    
    /// <summary>
    /// Crafting commands
    /// </summary>
    public enum craftCommand
    { 
        stoneArrowCommand,
        Spearcommand,
        molitovCommand,
        nailbombCommad,
        BarbedWireCommand,
        bandagesCommand,
      
    }
    
    /// <summary>
    /// The arrow button
    /// </summary>
    public Button stoneArrowButton;
    
    /// <summary>
    /// The spear button
    /// </summary>
    public Button SpearButton;
    
    /// <summary>
    /// The molotov button
    /// </summary>
    public Button molitovButton;
    
    /// <summary>
    /// The barbed wire button
    /// </summary>
    public Button barbedWireButton;
    
    /// <summary>
    /// The nail bomb button
    /// </summary>
    public Button nailBombButton;
    
    /// <summary>
    /// The bandages button
    /// </summary>
    public Button bandagesButton;
    
    /// <summary>
    /// The crafting table game object
    /// </summary>
    public GameObject CraftingTableGameObject { get; set; }
    
    private Dictionary<Item, CraftingRecipe> craftingRecipes = new Dictionary<Item, CraftingRecipe>();
    
    /// <summary>
    /// Adds the crafting recipe and listeners whilst unlocking the cursor
    /// </summary>
    private void Start()
    {
        // Unlock the cursor and make it visible
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;
        
        // Add listeners to the buttons
        stoneArrowButton.onClick.AddListener(() => HandleButtonClick(craftCommand.stoneArrowCommand));
        SpearButton.onClick.AddListener(() => HandleButtonClick(craftCommand.Spearcommand));
        molitovButton.onClick.AddListener(() => HandleButtonClick(craftCommand.molitovCommand));
        barbedWireButton.onClick.AddListener(() => HandleButtonClick(craftCommand.nailbombCommad));
        nailBombButton.onClick.AddListener(() => HandleButtonClick(craftCommand.BarbedWireCommand));
        bandagesButton.onClick.AddListener(() => HandleButtonClick(craftCommand.bandagesCommand));
        
        // Add the arrow recipe
        AddCraftingRecipe(stoneArrow, new CraftingRecipe
        {
            requiredMaterials = new Dictionary<string, int>
            {
                { wood, 1 },  
                { stone, 1 }  
            },
            quantity = 2 
        });
        
        // Add the spear recipe
        AddCraftingRecipe(spear, new CraftingRecipe
        {
            requiredMaterials = new Dictionary<string, int>
            {
                { wood, 4 },  
                { stone, 2 }    
            },
            quantity = 1 
        });

        // Add the molotov recipe
        AddCraftingRecipe(molotov, new CraftingRecipe
        {
            requiredMaterials = new Dictionary<string, int>
            {
                { bottle, 1},  
                { cloth, 1 }  
            },
            quantity = 1 
        });
        
        // Add the nail bomb recipe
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
        
        // Add the barbed wire recipe
        AddCraftingRecipe(barbedWire, new CraftingRecipe
        {
            requiredMaterials = new Dictionary<string, int>
            {
                { scrapMetal, 5 },  
               
            },
            quantity = 1
        });
        
        // Add the bandages recipe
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
    /// On button click handle the relevant crafting action
    /// </summary>
    /// <param name="action">The name of the crafting action to be executed</param>
    private void HandleButtonClick(craftCommand action)
    {
        switch (action)
        {
            // Arrow
            case craftCommand.stoneArrowCommand:
                Debug.Log("Button 1 pressed - Crafting action 1");
               
                ShowCraftingDescriptionUI(itemDescriptions[0], CraftedItemImages[0], "Stone Arrow");
                ShowCraftingMaterials(stoneArrow);
                selectedItem = stoneArrow;
                break;
            // Spear
            case craftCommand.Spearcommand:
                Debug.Log("Button 2 pressed - Crafting action 2");
              
                ShowCraftingDescriptionUI(itemDescriptions[1], CraftedItemImages[1], "Spear");
                ShowCraftingMaterials(spear);
                selectedItem = spear;
                break;
            // Molotov
            case craftCommand.molitovCommand:
             
                ShowCraftingDescriptionUI(itemDescriptions[2], CraftedItemImages[2], "Molitov");
                ShowCraftingMaterials(molotov);
                Debug.Log("Button 3 pressed - Crafting action 3");
                break;
            // Barbed Wire
            case craftCommand.BarbedWireCommand:
                Debug.Log("Button 4 pressed - Crafting action 4");
                
                ShowCraftingDescriptionUI(itemDescriptions[3], materialImages[3], "Barbed Wire");
                ShowCraftingMaterials(barbedWire);
                selectedItem = barbedWire;
                break;
            // Nail Bomb
            case craftCommand.nailbombCommad:
                Debug.Log("Button 5 pressed - Crafting action 5");
              
                ShowCraftingDescriptionUI(itemDescriptions[4], CraftedItemImages[4], "nailBomb");
                ShowCraftingMaterials(nailBomb);
                selectedItem = nailBomb;
                break;
            // Bandages
            case craftCommand.bandagesCommand:
                Debug.Log("Button 6 pressed - Crafting action 6");
               
                ShowCraftingDescriptionUI(itemDescriptions[5], CraftedItemImages[5], "Bandages");
                ShowCraftingMaterials(bandages);
                selectedItem = bandages;
                break;
            // Unknown action
            default:
                Debug.Log("Unknown button action");
                selectedItem = null;
                break;
        }
    }
    
    /// <summary>
    /// Add the crafting recipe to the dictionary
    /// </summary>
    /// <param name="item">The item to be crafted</param>
    /// <param name="recipe">The recipe of the item</param>
    private void AddCraftingRecipe(Item item, CraftingRecipe recipe)
    {
        if (!craftingRecipes.ContainsKey(item)) 
        {
            craftingRecipes.Add(item, recipe); 
        }
        else
        {
            Debug.LogWarning($"Crafting recipe for {item.name} already exists.");
        }
    }
    
    
   

    private void ShowCraftingMaterials(Item item)
    {
        if (craftingRecipes.ContainsKey(item))
        {
            CraftingRecipe recipe = craftingRecipes[item];

            
            foreach (Transform child in materialDisplayParent.transform)
            {
                Destroy(child.gameObject);
            }

          
            foreach (var material in recipe.requiredMaterials)
            {
                string materialKey = material.Key;
                int requiredAmount = material.Value;

                int playerAmount = GetPlayerMaterialAmount(materialKey);

               
                GameObject materialDisplay = Instantiate(materialDisplayPrefab, materialDisplayParent.transform);
                
              
                // Get all Image components in children of materialDisplay
                Image[] allImages = materialDisplay.GetComponentsInChildren<Image>();


                if (allImages.Length >= 2)
                {
                    Image secondImage = allImages[1];  // Get the second Image (index 1)
                    secondImage.sprite = GetMaterialSprite(materialKey);  // Set the sprite for the second image
                }
                else
                {
                    Debug.LogWarning("There are not enough Image components in the hierarchy.");
                }

                
              
                TMP_Text materialText = materialDisplay.GetComponentInChildren<TMP_Text>();
                materialText.text = $"{playerAmount} / {requiredAmount}";
            }
        }
        else
        {
            Debug.LogError(" does not contain Key ");
        }
    }

    private Sprite GetMaterialSprite(string materialKey)
    {
        // Map material keys to the corresponding index in the lists
        int index = GetMaterialIndex(materialKey);
        if (index >= 0 && index < materialImages.Count)
        {
            return materialImages[index]; 
        }
        return null;
    }
    
    private Sprite GetCraftedSprite(string materialKey)
    {
        // Map material keys to the corresponding index in the lists
        int index = GetMaterialIndex(materialKey);
        if (index >= 0 && index < CraftedItemImages.Count)
        {
            return CraftedItemImages[index]; 
        }
        return null;
    }

    private string GetMaterialDescription(string materialKey)
    {
       
        int index = GetMaterialIndex(materialKey);
        if (index >= 0 && index < itemDescriptions.Count)
        {
            return itemDescriptions[index]; 
        }
        return null;
    }
    
    private int GetMaterialIndex(string materialKey)
    {

        switch (materialKey)
        {
            case "stone":

                return 0;
            case "wood":

                return 1;
            case "cloth":

                return 2;
            case "scrapMetal":

                return 3;
            case "gunPowder":

                return 4;
            case "cream":

                return 5;
            default:
                return -1;
        }


    }
    
    
     public void CraftItem()
     {
         
         if (craftingRecipes.ContainsKey(selectedItem))
         {
             CraftingRecipe recipe = craftingRecipes[selectedItem];

             
             bool hasEnoughMaterials = true;

             foreach (var material in recipe.requiredMaterials)
             {
                 string requiredMaterialKey = material.Key;
                 int requiredAmount = material.Value;

             
                 int playerAmount = GetPlayerMaterialAmount(requiredMaterialKey);

                
                 if (playerAmount < requiredAmount)
                 {
                     hasEnoughMaterials = false;
                     break; 
                 }
             }

             if (hasEnoughMaterials)
             {
                 foreach (var material in recipe.requiredMaterials)
                 {
                     string requiredMaterialKey = material.Key;
                     int requiredAmount = material.Value;

                
                     SubtractMaterial(requiredMaterialKey, requiredAmount);
                     
                 }
                 
                 int quantityToAdd = recipe.quantity;
                 Debug.LogError("Crafting " + selectedItem.name + " x " + quantityToAdd);
               var  succesfullyAddedItem  =  InventoryManager.Instance.AddItem(selectedItem, quantityToAdd, -1);
               
               //Full inventory
               if (!succesfullyAddedItem)
               {
                  Instantiate(selectedItem.pickupPrefab, CraftingTableGameObject.transform.position, CraftingTableGameObject.transform.rotation); 
                

               }

                 ShowCraftingMaterials(selectedItem);
             }
             else
             {
                 
                 string missingMaterials = GetMissingMaterialsInfo(recipe);
                 string playerMaterials = GetPlayerMaterialsInfo(recipe);

                 Debug.Log("Not enough materials to craft " + selectedItem.name);
                 Debug.Log("Player has: " + playerMaterials);
                 Debug.Log("Missing: " + missingMaterials);
             }

         }
         else
         {
             Debug.Log("No crafting recipe found for " + selectedItem.name);
             
         }

        
         Debug.Log("Crafting completed");

     }
     private int GetPlayerMaterialAmount(string materialKey)
     {
         
         switch (materialKey)
         {
             case "stone":
                 return ResourceHolder.Instance.stoneAmount;
             case "wood":
                 return ResourceHolder.Instance.woodAmount;
             case "bottle":
                 return ResourceHolder.Instance.bottleAmount;
             case "cloth":
                 return ResourceHolder.Instance.clothAmount;
             case "scrapMetal":
                 return ResourceHolder.Instance.scrapMetalAmount;
             case "gunPowder":
     
                 return ResourceHolder.Instance.gunPowderAmount;
             case "cream":
                 return ResourceHolder.Instance.creamAmount;
             default:
                 return 0;
              
         }
       
     }
     
     private void SubtractMaterial(string materialKey, int amount)
     {
         switch (materialKey)
         {
             case "stone":
                 ResourceHolder.Instance.stoneAmount -= amount;
                 break;
             case "wood":
                 ResourceHolder.Instance.woodAmount -= amount;
                 break;
             case "bottle":
                 ResourceHolder.Instance.bottleAmount -= amount;
                 break;
             case "cloth":
                 ResourceHolder.Instance.clothAmount -= amount;
                 break;
             case "scrapMetal":
                 ResourceHolder.Instance.scrapMetalAmount -= amount;
                 break;
             case "gunPowder":
                 ResourceHolder.Instance.gunPowderAmount -= amount;
                 break;
             case "cream":
                 ResourceHolder.Instance.creamAmount -= amount;
                 break;
             default:
                 Debug.LogWarning("Material not recognised: " + materialKey);
              

                 break;
         }
     }

     private string GetPlayerMaterialsInfo(CraftingRecipe recipe)
     {
         List<string> playerMaterials = new List<string>();

         foreach (var material in recipe.requiredMaterials)
         {
             string materialKey = material.Key;
             int playerAmount = GetPlayerMaterialAmount(materialKey);
             playerMaterials.Add($"{materialKey}: {playerAmount}");
         }

         return string.Join(", ", playerMaterials);
     }
     private string GetMissingMaterialsInfo(CraftingRecipe recipe)
     {
         List<string> missingMaterials = new List<string>();

         foreach (var material in recipe.requiredMaterials)
         {
             string requiredMaterialKey = material.Key;
             int requiredAmount = material.Value;

             int playerAmount = GetPlayerMaterialAmount(requiredMaterialKey);

             if (playerAmount < requiredAmount)
             {
                 int missingAmount = requiredAmount - playerAmount;
                 missingMaterials.Add($"{requiredMaterialKey}: {missingAmount}");
             }
         }

         return string.Join(", ", missingMaterials);
     }

    /// <summary>
    /// we feed the values here to the UI
    /// </summary>
    
    void ShowCraftingDescriptionUI( string itemDescription, Sprite itemImage, string itemName)
    {
        CraftingUIParent.SetActive(true);
      currentCraftingDescription.text = itemDescription;
      currentCraftingSpriteObject.GetComponent<Image>().sprite = itemImage;
        currentCraftingName.text = itemName;
    }
    public void CloseCraftingUI()
    {
       
        GameManager.Instance.CraftingClosed();
        gameObject.SetActive(false);
    }
   
}
