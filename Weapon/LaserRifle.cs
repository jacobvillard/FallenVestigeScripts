using System.Collections;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using Player;
using UnityEngine;

namespace Inventory.Items {
    /// <summary>
    /// A child of item component that will handle the laser rifles logic
    /// </summary>
    public class LaserRifle : ItemComponent 
    {
        // TODO: [RenameVariables]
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
    
        //Overheating system
        [SerializeField] private float maxHeat = 100f; //Maximum heat level
        [SerializeField] private float heatPerShot = 20f;//Heat generated per shot   
        [SerializeField] private float cooldownRate = 10f; //Heat dissipation rate
        private float currentHeat = 0f; //Current heat level
        private bool isOverheated = false;//Is the weapon overheated?

        //Auto fire
        [SerializeField] private float fireRate = 0.2f; 
        private float _nextFireTime; // Time until
        
        //Sound references
        [SerializeField] private string dryFire = "ColtDryFire";
        [SerializeField] private string fire = "LaserShoot";
        [SerializeField] private string overheatSound = "LaserOverheat";

        //Sound range
        [SerializeField] private float soundRange = 30f; 
        
        //Emissive material
        [SerializeField] private Renderer weaponRenderer; // Renderer with emissive material
        [SerializeField] private Color usableColor = Color.white; // Usable color
        [SerializeField] private Color overheatedRed = Color.red; // Overheated red
        [SerializeField] private Color overheatedRedDark = Color.red; // Overheated lerp color
        [SerializeField] private float newIntensity = 10f; // New intensity
        [SerializeField] private float originalIntensity = 5f; // Original intensity
        [SerializeField] private float intensityTime = 0.05f; 
        [SerializeField] private float colorTime = 1f; 
        
        private Material _weaponMaterial;
        private static readonly int EmissiveColor = Shader.PropertyToID("_EmissiveColor");
        
        //Player reference
        //private PlayerController _player;
        private Player.Player _playerNew;
        private PlayerController _playerController;
        private AnimController _animController;

        /// <summary>
        /// Provide warnings for missing refs, grab components, and set the weapon materials
        /// </summary>
        private void Start() {
            // Log warnings for missing values
            if (bulletSpawnPoint == null) 
                Debug.LogWarning("Bullet Spawn Point not set");
            if (bulletPrefab == null) 
                Debug.LogWarning("Bullet Prefab not set");
            if (bulletForce == 0)
                Debug.LogWarning("Bullet Force not set");

            // Get player reference
            //_player = GameManager.Instance.player.GetComponent<PlayerController>();
            _playerNew = GameManager.Instance.player.GetComponent<Player.Player>();
            _playerController = GameManager.Instance.player.GetComponent<PlayerController>();
            _animController = GetComponent<AnimController>();
            weaponRenderer = GameManager.Instance.armsAnimator.transform.GetComponentInChildren<AnimRefs>().weaponRenderer;
            fireRate = ItemData.fireRate;
            
            _weaponMaterial = weaponRenderer.sharedMaterials[1];
            _weaponMaterial.EnableKeyword("_EMISSION");
            _weaponMaterial.SetColor(EmissiveColor, usableColor);
            _weaponMaterial.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }

        /// <summary>
        /// If the weapon is not overheated and it can be used check for input and use it if possible
        /// </summary>
        private void Update() {
            //Cooling down
            if (currentHeat > 0) {
                CoolDown();
            }

            // Handle shooting if not overheated
            if (!isOverheated && CanUse()) {
                // Auto fire
                if (Input.GetKey(InventoryManager.Instance.UseItem) && Time.time >= _nextFireTime) {
                    AutoFire();
                }
            }
            
            //Audio for dry fire
            if (Input.GetKeyDown(InventoryManager.Instance.UseItem) && isOverheated) AudioManager.Instance.PlaySoundByName(dryFire, 2, null);
            
            
            //Handle ads
            if (Input.GetKeyDown(InventoryManager.Instance.Ads)) {
                AimDownSight();
            }
        }

        /// <summary>
        /// Auto-fire logic
        /// </summary>
        private void AutoFire() {
            //Call the Use method to shoot
            Use();
            
            //Set the next fire time
            _nextFireTime = Time.time + fireRate; 
        }

        /// <summary>
        /// Aiming down sight logic (placeholder)
        /// </summary>
        private void AimDownSight() {
            //Debug.Log("Aiming down sight");
            // Implement ADS (Aim Down Sight) logic here.
        }

        /// <summary>
        /// Shooting logic for the laser rifle.
        /// </summary>
        public override void Use() {
            //Check if overheated
            if (currentHeat + heatPerShot >= maxHeat) {
                Overheat();
            } 
            else {
                //Shoot the bullet
                Shoot();
                
                //Increase heat
                currentHeat += heatPerShot;
                //Debug.Log("Heat: " + currentHeat);
                
                StartCoroutine(LerpEmissionIntensity(usableColor, newIntensity, originalIntensity, intensityTime));
            }
        }

        /// <summary>
        /// Shoot a bullet.
        /// </summary>
        private void Shoot() {
            
            //_animController.UseAnimation();
            
            var layerMask = ~LayerMask.GetMask("Bullet","Player", "Ignore Raycast");

            // Ray casts used to calculate direction of bullet 
            var ray = GameManager.Instance.playerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

            RaycastHit  hit;

            var targetPoint = Physics.Raycast(ray, out  hit ,Mathf.Infinity, layerMask) ? hit.point : ray.GetPoint(1000); // default if we hit nothing
            
            // Calculate position for the bullet
            var position = bulletSpawnPoint.position;
            
            // Add player movement direction to bullet spawn position to account for player movement
            // TODO: Add this back
            //var playerVelocity = _player.GetComponent<CharacterController>()?.velocity ?? Vector3.zero;
            const float bulletTravelTime = 0.05f;
            //var movementOffset = playerVelocity * bulletTravelTime; 
            //position += movementOffset;
            
            // Calculate direction for the bullet
            var direction = (targetPoint - position).normalized;
            
            //Prevent shooting backwards
            if (Vector3.Dot(transform.forward, direction) < 0 || Vector3.Dot(transform.forward, direction) > 1 && Vector3.Dot(transform.forward, direction) < 5)
            {
                direction = (ray.GetPoint(1000) - position).normalized;
            }
            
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

            //Play sound for shooting
            AudioManager.Instance.PlaySoundByName(fire, 2, null);

            //Emit sound to attract enemies
            //_player.EmitSound(ItemData.soundRange);
            EmitSound(ItemData.soundRange);
        }
        
        /// <summary>
        /// Emit sound to attract enemies
        /// </summary>
        /// <param name="weaponSoundRange">The range at which enemies can hear the sound</param>
        private void EmitSound(float weaponSoundRange)
        {
            ICommandPlayer emitSoundCommandPlayer = new EmitSoundCommandPlayer(weaponSoundRange);
            emitSoundCommandPlayer.Execute(_playerNew);
        }
        
        /// <summary>
        /// The amount of damage to apply
        /// </summary>
        /// <returns>The amount of damage to apply</returns>
        private float DamageAmount() {
            var damage = ItemData.damage;
            damage += (damage * ItemData.percentageIncrease);
            
            var isCriticalHit = UnityEngine.Random.Range(0, 100) < ItemData.criticalHitChance;
            if (isCriticalHit) {
                damage *= 1.5f; 
                //_player.BloodLust();
                _playerController.CallBloodLustCommand();
            }

            return damage; 
        }

        /// <summary>
        /// Handles Overheating the weapon.
        /// </summary>
        private void Overheat() {
            isOverheated = true;
            StartCoroutine(ContinuousOverheatedLerp(overheatedRed, overheatedRedDark));
            AudioManager.Instance.PlaySoundByName(overheatSound, 2, null);
            //Debug.Log("HOT");
        }

        /// <summary>
        /// Cool down the rifle
        /// </summary>
        private void CoolDown() {
            //Cool down the weapon
            currentHeat -= cooldownRate * Time.deltaTime;
            
            //Reset overheat if heat is 0
            if (currentHeat <= 0) {
                currentHeat = 0;
                isOverheated = false;
                //Debug.Log("Ready.");
            }
        }

        /// <summary>
        /// Reset states on disable
        /// </summary>
        private void OnDisable() {
            InventoryManager.Instance.isLaserRifleOverheated = isOverheated;
            InventoryManager.Instance.laserRifleHeat = currentHeat;
            InventoryManager.Instance.laserRifleCoolDownRate = cooldownRate;
        }
        
        /// <summary>
        /// Reset states on enable
        /// </summary>
        private void OnEnable() {
            if(!InventoryManager.Instance)return;
            isOverheated = InventoryManager.Instance.isLaserRifleOverheated ;
            if(isOverheated)StartCoroutine(ContinuousOverheatedLerp(overheatedRed, overheatedRedDark));
            currentHeat = InventoryManager.Instance.laserRifleHeat;
            if(InventoryManager.Instance.laserRifleCoolDownRate > 0) cooldownRate = InventoryManager.Instance.laserRifleCoolDownRate ;
        }

        /// <summary>
        /// Increase the intensity when weapon is fired
        /// </summary>
        /// <param name="color">the color we are using for the lerp</param>
        /// <param name="laserNewIntensity">the intensity we will go to</param>
        /// <param name="laserOriginalIntensity">the original intensity</param>
        /// <param name="duration">how long the entire process will take</param>
        /// <returns>Enumerator that waits for a frame before continuing</returns>
        private IEnumerator LerpEmissionIntensity(Color color, float laserNewIntensity, float laserOriginalIntensity, float duration) {
            float time = 0;
            // Lerp to new intensity
            while (time < duration/2) {
                time += Time.deltaTime;
                var intensity = Mathf.Lerp(laserOriginalIntensity, laserNewIntensity, time / duration);
                _weaponMaterial.SetColor(EmissiveColor, color * intensity);
                yield return null;
            }
            _weaponMaterial.SetColor(EmissiveColor, color * laserNewIntensity);
            
            // Lerp back to original intensity
            while (time < duration/2) {
                time += Time.deltaTime;
                var intensity = Mathf.Lerp(laserNewIntensity, laserOriginalIntensity, time / duration);
                _weaponMaterial.SetColor(EmissiveColor, color * intensity);
                yield return null;
            }
            _weaponMaterial.SetColor(EmissiveColor, color * laserOriginalIntensity);
        }

        /// <summary>
        /// Continuously lerp between two colors when overheated
        /// </summary>
        /// <param name="originalColor">The original colour of the laser rifle</param>
        /// <param name="newColor">The new colour of the laser rifle</param>
        /// <returns></returns>
        private IEnumerator ContinuousOverheatedLerp(Color originalColor, Color newColor) {
            // Lerp between two colors while overheated
            while (isOverheated) {
                yield return LerpColor(originalColor, newColor, colorTime);
                yield return LerpColor(newColor, originalColor, colorTime);
            }
            
            // Reset to usable color when exiting overheated state
            _weaponMaterial.SetColor(EmissiveColor, usableColor);
        }
        
        /// <summary>
        /// Lerp between two colors
        /// </summary>
        /// <param name="startColor">The starting colour of the laser rifle</param>
        /// <param name="endColor">The ending colour of the laser rifle</param>
        /// <param name="duration">The duration that the lerp should last</param>
        /// <returns>Enumerator that waits a frame before continuing</returns>
        private IEnumerator LerpColor(Color startColor, Color endColor, float duration) {
            float time = 0;
            while (time < duration) {
                time += Time.deltaTime;
                var newColor = Color.Lerp(startColor, endColor, time / duration);
                _weaponMaterial.SetColor(EmissiveColor, newColor);
                yield return null;
            }
            _weaponMaterial.SetColor(EmissiveColor, endColor);
        }
    }
}
