using Inventory;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;

/// <summary>
/// Class to handle the Melee Weapon
/// </summary>
public class MeleeWeapon : MonoBehaviour, IRefreshKeybindings
{
    private float _attackCooldown = 2f;
    private float _attackCooldownTimer;
    
    [SerializeField] private KeyCode attackKey = KeyCode.Mouse0;
    
    private Animation _anim;
    [Header("Melee Weapon Scriptable Object")]
    [SerializeField] private Item meleeWeapon;

    // Temp bool for axe sfx
    [SerializeField] private bool weaponIsAxe;
    
    [SerializeField] private AnimController animController;

    /// <summary>
    /// Sets the values from the scriptable object and grabs the animation component
    /// </summary>
    private void Start()
    {
        _attackCooldown = meleeWeapon.attackCooldown;
        _anim = gameObject.GetComponent<Animation>();
        RefreshKeybindings();
        if(animController == null) animController = GetComponent<AnimController>();
    }
    
    /// <summary>
    /// Refreshes the keybindings for the melee weapon
    /// </summary>
    public void RefreshKeybindings() {
        attackKey = InventoryManager.Instance.inputSo.GetKeyForAction("primaryUseItem", attackKey);
    }
    
    /// <summary>
    /// Performs attacks if they are not on cooldown after the player has pressed the attack button. Handles the cooldown timer.
    /// </summary>
    private void LateUpdate()
    {
        if (Input.GetKeyDown(attackKey) && _attackCooldownTimer <= 0 && !(GameManager.Instance.gameIsPaused || GameManager.Instance.inSettings || GameManager.Instance.inInventoryWheel ||GameManager.Instance.inWatchUi 
                                                                          || GameManager.Instance.inFullscreenWatchUi || GameManager.Instance.inConfirmationBox || GameManager.Instance.inGameEndUI 
                                                                          || GameManager.Instance.playerIsDead || GameManager.Instance.inDecoderUI))
        {
            animController.UseAnimation();
            _anim.Play();
            _attackCooldownTimer = _attackCooldown;

            // Temp
            if (weaponIsAxe)
            {
                Debug.Log("axe sfx");
                //AudioManager.Instance.PlayOneShot(AudioManager.Instance.sounds[Random.Range(8, 12)], gameObject);
                
                string[] pickupClips = { "Axe01", "Axe02", "Axe03", "Axe04", "Axe05" };
                var randomName = pickupClips[Random.Range(0, pickupClips.Length)];
                AudioManager.Instance.PlayClipAtPoint(AudioManager.Instance.asset.GetAudioClipByName(randomName), transform.position);
            }
            else {
                AudioManager.Instance.PlaySoundByName("knifeSwing", 2, null);
            }
        }
        else
        {
            _attackCooldownTimer -= Time.deltaTime;
        }
    }
}

