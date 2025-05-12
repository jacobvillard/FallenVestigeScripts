using System;
using System.Collections;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using Player;
using UnityEngine;

namespace Inventory.Items {
    /// <summary>
    /// A child of item component that will handle the guns logic
    /// </summary>
    public class Weapon : ItemComponent {
        /// <summary>
        /// This is the point the bullet is spawned at
        /// </summary>
        [SerializeField] private Transform bulletSpawnPoint;

        /// <summary>
        /// The bullet prefab
        /// </summary>
        [SerializeField] private GameObject bulletPrefab;
    
        /// <summary>
        /// The bullet force
        /// </summary>
        [SerializeField] private float bulletForce;

        //Ammo
        [SerializeField] private float maxAmmoCount = 5;
        [SerializeField] private float ammoCount;
        
        //Sound refs
        [SerializeField] private string dryFire = "ColtDryFire";
        [SerializeField] private string fire = "ColtShoot";
        [SerializeField] private string magIn = "ColtMagIn";
        [SerializeField] private string magOut = "ColtMagOut";
        
        //Auto fire
        [SerializeField] private bool auto;
        [SerializeField] private float fireRate = 0.2f; 
        private float _nextFireTime; 
        
        //Bool for reloading
        private bool _isReloading;

        //int for reload time
        [SerializeField]private float reloadTime = 1.8f;
        [SerializeField]private float reloadPost = 1;
        
        //String for custom reload animation
        [SerializeField]private string reloadAnim;

        //Player ref
        //private PlayerController _player;
        private Player.Player _playerNew;
        private PlayerController _playerController;
        private AnimController _animController;

        private void Start() {

            //Log warnings for missing values
            if (bulletSpawnPoint == null) 
                Debug.LogWarning("Bullet Spawn Point not set");
            if (bulletPrefab == null) 
                Debug.LogWarning("Bullet Prefab not set");
            if (bulletForce == 0)
                Debug.LogWarning("Bullet Force not set");
            
            //Set ammo count
            ammoCount = maxAmmoCount;
            
            //Get player ref
            _playerNew = GameManager.Instance.player.GetComponent<Player.Player>(); 
            _playerController = GameManager.Instance.player.GetComponent<PlayerController>();
            _animController = GetComponent<AnimController>(); //Get the animation controller
            
            //If the inventory manager has an equipped item, update the ammo UI
            if (InventoryManager.Instance.CurrentEquippedItem.GetComponent<ItemComponent>().ItemData == ItemData)
            {
                UpdateAmmoUI();
            }
            
            // Subscribe to the ammo picked up event
            InventoryInteractable.ammoPickedUp += UpdateAmmoUI;
        }

        /// <summary>
        /// Remove subscriptions on destroy
        /// </summary>
        private void OnDestroy()
        {
            InventoryInteractable.ammoPickedUp -= UpdateAmmoUI;
        }

        /// <summary>
        /// Update the ammo UI when the weapon is enabled
        /// </summary>
        private void OnEnable() {
            UpdateAmmoUI();
        }

        /// <summary>
        /// Handle the input for the weapon
        /// </summary>
        private void LateUpdate() {

            // Handle aiming down sight and reloading
            if (Input.GetKeyDown(InventoryManager.Instance.Ads) && !_isReloading) {
                AimDownSight();
            }
            else if (Input.GetKeyDown(InventoryManager.Instance.Reload) && !_isReloading && ammoCount < maxAmmoCount) {
                Reload();
            }
            
            //Handle shooting
            if (!_isReloading && CanUse()) {
                if (auto) {
                    //Auto fire
                    if (Input.GetKey(InventoryManager.Instance.UseItem) && Time.time >= _nextFireTime) {
                        AutoFire();
                        //Play reload animation
                        if(ItemData.itemName == "AK-63")_animController.CustomAnimation("AKSHOOT", false, true);
                    }
                    else {
                        if(ItemData.itemName == "AK-63")_animController.CustomAnimation("AKSHOOT", false, false);
                    }
                } 
                else {
                    //Single fire
                    if (Input.GetKeyDown(InventoryManager.Instance.UseItem)) {
                        Use();
                        if(ItemData.itemName == "AK-63")_animController.CustomAnimation("AKSHOOT", false, true);
                    }
                    else {
                        if(ItemData.itemName == "AK-63")_animController.CustomAnimation("AKSHOOT", false, false);
                    }
                }
            }
            else {
                if(ItemData.itemName == "AK-63")_animController.CustomAnimation("AKSHOOT", false, false);
            }
        }

        /// <summary>
        /// Auto-fire logic
        /// </summary>
        private void AutoFire() {
            if (Time.time < _nextFireTime)return;
            Use();
            _nextFireTime = Time.time + fireRate; 
        }
    
        /// <summary>
        /// Ads animation
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private void AimDownSight() {
            //throw new System.NotImplementedException();
        }
    
        /// <summary>
        /// Shooting logic for weapons
        /// </summary>
        public override void Use() {
            if (!CanUse()) return;
            
            //If there is no ammo left
            if (ammoCount <= 0) {
                AudioManager.Instance.PlaySoundByName(dryFire, 2, null);
            }
            //Else shoot a bullet
            else {
                Shoot();
            }
        }

        /// <summary>
        /// Shoot a bullet
        /// </summary>
        private void Shoot() {
            
            // Subtract one from our ammo count
            ammoCount--;
            
            // Play the use animation
            _animController.UseAnimation(); 
            
            var layerMask = ~LayerMask.GetMask("Bullet","Player", "Ignore Raycast");

            // Ray casts used to calculate direction of bullet 
            var ray = GameManager.Instance.playerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

            RaycastHit  hit;

            // Check if we hit something
            var targetPoint = Physics.Raycast(ray, out  hit ,Mathf.Infinity, layerMask) ? hit.point : ray.GetPoint(1000); // default if we hit nothing

            // Calculate position for the bullet
            var position = bulletSpawnPoint.position;
            
            // Add player movement direction to bullet spawn position to account for player movement
            var playerVelocity = _playerNew.GetComponent<CharacterController>()?.velocity ?? Vector3.zero;
            const float bulletTravelTime = 0.05f;
            var movementOffset = playerVelocity * bulletTravelTime; 
            position += movementOffset;
            
            // Calculate direction for the bullet
            var direction = (targetPoint - position).normalized;
            
            //Prevent shooting backwards
            if (Vector3.Dot(transform.forward, direction) < 0 || Vector3.Dot(transform.forward, direction) > 1 && Vector3.Dot(transform.forward, direction) < 5)
            {
                direction = (ray.GetPoint(1000) - position).normalized;
            }
            
            // Offset the bullet to match the arms offset - Can remove if needed
            position.y += 0.07f;
            
            // Instantiate Bullet with calculated direction
            var bullet = Instantiate(bulletPrefab, position, Quaternion.LookRotation(direction));
            bullet.transform.parent = null;
            
            // Set the owner layer of the bullet 
            var bulletComponent = bullet.GetComponent<Bullet>();
            bulletComponent.ownerLayer = _playerNew.gameObject.layer;
            bulletComponent.damageAmount = DamageAmount();

            // Apply velocity directly to Rigidbody
            var rb = bullet.GetComponent<Rigidbody>();
            rb.linearVelocity = direction * bulletForce;

            // Play sound and emit sound for AI awareness
            AudioManager.Instance.PlaySoundByName(fire, 2, null);
            //_player.EmitSound(ItemData.soundRange);
            EmitSound(ItemData.soundRange);

            // Update UI
            UpdateAmmoUI();

            // Debugging ray and logs
            //var hitObject = hit.collider.gameObject;
            //Debug.Log("Hit object: " + hitObject.name + " at point: " + hit.point + "On layer: " + hitObject.layer);
            //Debug.Log("Bullet spawn position: " + position);
            //Debug.Log("Bullet target point: " + targetPoint);
            //Debug.Log("Calculated bullet direction: " + direction);
            Debug.DrawRay(bulletSpawnPoint.position, direction * 10, Color.red, 1f);
        }
        
        /// <summary>
        /// Play the weapon fire SFX
        /// </summary>
        /// <param name="soundRange">The range of the sound</param>
        private void EmitSound(float soundRange)
        {
            ICommandPlayer emitSoundCommandPlayer = new EmitSoundCommandPlayer(soundRange);
            emitSoundCommandPlayer.Execute(_playerNew);
        }

        /// <summary>
        /// Calculate the damage amount to apply and if it is a critical hit
        /// </summary>
        /// <returns></returns>
        private float DamageAmount() {
            var damage = ItemData.damage;
            damage += (damage * ItemData.percentageIncrease);
            
            //Critical hit
            var isCriticalHit = UnityEngine.Random.Range(0, 100) < ItemData.criticalHitChance;
            if (isCriticalHit) {
                damage *= 1.5f; 
                //_player.BloodLust();
                Debug.LogError($"Bloodlust was called from weapon at a chance of {ItemData.criticalHitChance}");
                _playerController.CallBloodLustCommand();
            }

            return damage; 
        }

        /// <summary>
        /// Reload the weapon
        /// </summary>
        private void Reload() {
            StartCoroutine(ReloadMag());
        }

        /// <summary>
        /// Plays reload sounds and then reloads the magazine
        /// </summary>
        /// <returns></returns>
        private IEnumerator ReloadMag() 
        {
            //Set flag
            _isReloading = true;

            //Set mag count for different weapons
            switch (ItemData.itemName) 
            {
                case "Colt": 
                {
                    if (ResourceHolder.Instance.PistolAmmoAmount > 0)
                    {
                        //Reduce ammo count
                        ResourceHolder.Instance.PistolAmmoAmount--;
                        //Play reload animation
                        _animController.CustomAnimation(reloadAnim, true, false);
                        //Sound effects
                        AudioManager.Instance.PlaySoundByName(magOut, 2, null);
                        yield return new WaitForSeconds(reloadTime);
                        AudioManager.Instance.PlaySoundByName(magIn, 2, null);
                        yield return new WaitForSeconds(reloadPost);
                        
                        //Reset ammo count
                        ammoCount = maxAmmoCount;
                    }
                    break;
                }
                case "AK-63": 
                {
                    if (ResourceHolder.Instance.RifleAmmoAmount > 0)
                    {
                        //Remove one ammo from the rifle ammo count
                        ResourceHolder.Instance.RifleAmmoAmount--;
                        //Play reload animation
                        _animController.CustomAnimation(reloadAnim, true, false);
                        //Sound effects
                        AudioManager.Instance.PlaySoundByName(magOut, 2, null);
                        yield return new WaitForSeconds(reloadTime);
                        AudioManager.Instance.PlaySoundByName(magIn, 2, null);
                        yield return new WaitForSeconds(reloadPost);
                        
                        //Reset ammo count
                        ammoCount = maxAmmoCount;
                    }
                    break;
                }
                case "Shotgun":
                {
                    if (ResourceHolder.Instance.ShotgunAmmoAmount > 0)
                    {
                        //Remove one from the shotgun ammo count
                        ResourceHolder.Instance.ShotgunAmmoAmount--;
                        //Play reload animation
                        _animController.CustomAnimation(reloadAnim, true, false);
                        //Sound effects
                        AudioManager.Instance.PlaySoundByName(magOut, 2, null);
                        yield return new WaitForSeconds(reloadTime);
                        AudioManager.Instance.PlaySoundByName(magIn, 2, null);
                        yield return new WaitForSeconds(reloadPost);
                        
                        //
                        
                        //Reset ammo count 
                        ammoCount = maxAmmoCount;
                    }
                    break;
                }
                default: 
                {
                    // If the item does not exist fallback to the pistol
                    if (ResourceHolder.Instance.PistolAmmoAmount > 0)
                    {
                        //Remove one from the pistol ammo count
                        ResourceHolder.Instance.PistolAmmoAmount--;
                        //Play reload animation
                        _animController.CustomAnimation(reloadAnim, true, false);
                        //Sound effects
                        AudioManager.Instance.PlaySoundByName(magOut, 2, null);
                        yield return new WaitForSeconds(reloadTime);
                        AudioManager.Instance.PlaySoundByName(magIn, 2, null);
                        yield return new WaitForSeconds(reloadPost);
                        
                        //Reset ammo count
                        ammoCount = maxAmmoCount;
                    }
                    break;
                }
            }

            // - Ensure we do not have infinite ammo by not having the ammo counter reset here

            //Reset flag
            _isReloading = false;

            //Update UI
            UpdateAmmoUI();
        }
        
        /// <summary>
        /// Update the ammo UI
        /// </summary>
        private void UpdateAmmoUI() {
            // Update the ammo count
            GameManager.Instance.ammoText.text =  + ammoCount + "/" + maxAmmoCount;
 
            //Update the magazine count
            GameManager.Instance.magazineText.text = ItemData.itemName switch 
            {
                "Colt" => +ResourceHolder.Instance.PistolAmmoAmount + "/" + ResourceHolder.Instance.MaxPistolAmmoAmount + " .38acp",
                "AK-63" => +ResourceHolder.Instance.RifleAmmoAmount + "/" + ResourceHolder.Instance.MaxRifleAmmoAmount + " .7.62mm",
                "Shotgun" => +ResourceHolder.Instance.ShotgunAmmoAmount + "/" + ResourceHolder.Instance.MaxShotgunAmmoAmount + " .12gauge",
                _ => "Weapon name does not exist!"
            };
        }

        /// <summary>
        /// If player switches weapons, stop reloading
        /// </summary>
        private void OnDisable() {
            StopCoroutine(ReloadMag()); //Stop the reload coroutine
            _isReloading = false; //Set the reloading flag to false
            GameManager.Instance.RadialUpdate(1,1); //Update the radial UI
            GameManager.Instance.ammoText.text = ""; // Clear the ammo text
            GameManager.Instance.magazineText.text = ""; // Clear the magazine text
        }
    }
}
