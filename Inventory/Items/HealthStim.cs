using Inventory;
using Managers;
using Managers.SingletonManagers;
using Player;
using UnityEngine;

/// <summary>
/// HealthStim class that heals the player when used.
/// </summary>
public class HealthStim : ItemComponent
{
    //private PlayerController _player;
    private Player.Player _playerNew; //The player controller
    private Health _health; //The health component
    private AnimController _animController; //The animation controller
    
    //Flag prevents the function being called multiple times
    private bool usedFlag = false;
    
    [SerializeField]private float healthAmount = 30f;

    /// <summary>
    /// Resets the usedFlag to false when the item is enabled
    /// </summary>
    private void OnEnable()
    {
        usedFlag = false;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        //Get reference 
        _health = GameManager.Instance.player.GetComponent<Health>();
        _animController = GetComponent<AnimController>();
    }

    // Update is called once per frame
    private void Update()
    {
        //If item is used
        if (Input.GetKeyDown(InventoryManager.Instance.UseItem) && CanUse()) {
            Use();
        }
    }
    
    /// <summary>
    /// Healing logic for stim
    /// </summary>
    public override void Use() {
        
        //Prevent multiple uses
        if (usedFlag) return; 
        usedFlag = true;
        
        
        //Play the animation
        _animController.UseAnimation();

        //Heal the player
        _health.Heal(healthAmount);
        
        //Play the sound
        AudioManager.Instance.PlaySoundByName("healthStim", 2, null);    
        
        //Remove the item from the inventory
        InventoryManager.Instance.HolsterItem(true);
        InventoryManager.Instance.RemoveItem(ItemData, 1, InventoryManager.Instance.currentItemIndex);

    }
}
