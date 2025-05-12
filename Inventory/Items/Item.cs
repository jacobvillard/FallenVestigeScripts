using UnityEngine;

/// <summary>
/// Scriptable object to represent game items
/// </summary>
[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Item : ScriptableObject {
    public string id; //Unique identifier for the item
    public string itemName; //Name of the item
    public string description; //Description of the item
    public Sprite spriteIcon;   //Icon of the item
    public GameObject prefab;   //Prefab of the item
    public GameObject pickupPrefab; //Prefab of the item for the player to drop
    public bool isConsumable; //Is the item consumable
    public int maxStackSize; //The maximum stack size of the item
    public Color btnColor; //The color of the button for the item
    
    public float fireRate; //The fire rate of the weapon
    public int ammoCount; //The ammo count of the weapon
    public int soundRange; //The sound range of the weapon
    public int criticalHitChance; //The critical hit chance of the weapon
    public int percentageIncrease; //The percentage increase of the weapon
    [Range(0f, 5f)] public float attackCooldown = 2f; //The attack cooldown of the weapon
    [Range(0f, 200f)] public float damage = 100f;  //The damage of the weapon
    
}

/// <summary>
/// Variant of item for weapons
/// </summary>
[CreateAssetMenu(fileName = "New Weapon", menuName = "Inventory/Weapon")]
public class Weapon : Item {
    public float fireRate;  //The fire rate of the weapon
    public int ammoCount;   //The max ammo count of the weapon
    public int soundRange;  //The sound range of the weapon
    public int criticalHitChance;   //The critical hit chance of the weapon
    public int percentageIncrease;  //The percentage increase of the weapon
    [Range(1f, 5f)] public float attackCooldown = 2f; //The attack cooldown of the weapon
    [Range(10f, 200f)] public float damage = 100f;   //The damage of the weapon
}

