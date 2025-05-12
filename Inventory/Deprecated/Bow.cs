using System.Collections;
using System.Collections.Generic;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using Player;
using UnityEngine;
using UnityEngine.Serialization;

// namespace Inventory.Items
namespace Inventory.Items {
    /// <summary>
    /// A child of item component that will handle the bows logic [Obsolete]
    /// </summary>
    public class Bow : ItemComponent {
    
        
        
        /// <summary>
        /// This is the point the arrow is spawned at
        /// </summary>
        [SerializeField] private Transform arrowSpawnPoint;
        
        
        /// <summary>
        /// The arrow prefab
        /// </summary>
        [SerializeField] private GameObject arrowPrefab;
    
        /// <summary>
        /// The arrow force
        /// </summary>
        [SerializeField] private float arrowForceMin;
        [SerializeField] private float arrowForceMax;
    
    
        /// <summary>
        /// Maximum ammo count
        /// </summary>
        [SerializeField] private float maxAmmoCount = 1;
        [SerializeField] private float ammoCount;

        
        /// <summary>
        /// Maximum draw time
        /// </summary>
        [SerializeField] private float maxDrawTime = 3f;

        private GameObject _currentArrow;
        private bool _isDrawing;
        private bool _isReloading;
        private float _drawStartTime;
        
        [SerializeField]private string drawBow = "bowDraw";
        [SerializeField]private string drawRelease = "bowRelease";
        
        
        //Player ref
        //private PlayerController _player;
        private Player.Player _playerNew;
        private PlayerController _playerController;
        
        private void Start() {
            //Set ammo count
            ammoCount = maxAmmoCount;
            
            //Get player ref
            //_player = GameManager.Instance.player.GetComponent<PlayerController>();
            _playerNew = GameManager.Instance.player.GetComponent<Player.Player>();
            _playerController = GameManager.Instance.player.GetComponent<PlayerController>();
        }
    
        private void Update() {
            //key binds
            if (Input.GetKeyDown(InventoryManager.Instance.UseItem)) {
                StartDraw();
            }
            if (Input.GetKeyUp(InventoryManager.Instance.UseItem)) {
                ReleaseArrow();
            }
            if (Input.GetKeyDown(InventoryManager.Instance.Ads)) {
                AimDownSight();
            }
            
            //Visually update arrow draw position
            if (_isDrawing) {
                UpdateArrowDrawPosition();
            }
        }
        

    
        /// <summary>
        /// Start drawing the bow
        /// </summary>
        private void StartDraw() {
            if (!CanUse() || _isReloading || _isDrawing) {
                return;
            }

            if (ammoCount <= 0) {
                
                Reload();
            } 
            
            _isDrawing = true;
            _drawStartTime = Time.time;

            //Spawn arrow 
            if (_currentArrow == null) {
                _currentArrow = Instantiate(arrowPrefab, arrowSpawnPoint);
                var arrowColliders = _currentArrow.GetComponents<Collider>();
                foreach (var col in arrowColliders) {
                    col.enabled = false;
                }
                _currentArrow.transform.SetParent(transform);
                _currentArrow.transform.localPosition = Vector3.zero; 
            }
            
            //Play draw sound
            //AudioManager.Instance.PlaySoundByName(drawBow, 2, null);

        }

        /// <summary>
        /// Release the arrow and shoot
        /// </summary>
        private void ReleaseArrow() {
            if (!_isDrawing) return;

            _isDrawing = false;
            
            var drawDuration = Time.time - _drawStartTime;
            var forceMultiplier = Mathf.Clamp01(drawDuration / maxDrawTime); 
            var arrowForce = Mathf.Lerp(arrowForceMin, arrowForceMax, forceMultiplier);

            Shoot(arrowForce);
            
            _currentArrow = null;
        }
        
        /// <summary>
        /// Update the position of the arrow during the draw phase
        /// </summary>
        private void UpdateArrowDrawPosition() {
            if (_currentArrow) {
                var drawDuration = Time.time - _drawStartTime;
                var drawProgress = Mathf.Clamp01(drawDuration / maxDrawTime);

                // Move the arrow back visually based on draw progress
                _currentArrow.transform.localPosition = Vector3.Lerp(Vector3.zero, new Vector3(0, 0, -0.5f), drawProgress);  
            }
        }
        


        /// <summary>
        /// Shooting the arrow
        /// </summary>
        /// <param name="arrowForce">The force applied to the arrow</param>
        private void Shoot(float arrowForce) {
            ammoCount--;
            
            var layerMask = ~LayerMask.GetMask("Bullet","Player", "Ignore Raycast");


            //Raycast to get the target point
            var ray = GameManager.Instance.playerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            var targetPoint = Physics.Raycast(ray, out var hit, Mathf.Infinity, layerMask) ? hit.point : ray.GetPoint(1000);

            //Target direction
            var direction = targetPoint - arrowSpawnPoint.position;
            
            //Detach and shoot 
            var arrow = _currentArrow;
            _currentArrow.transform.SetParent(null);
            var rb = arrow.GetComponent<Rigidbody>();
            var arrowComponent = arrow.GetComponent<Arrow>();
            arrowComponent.ownerLayer = _playerNew.gameObject.layer;
            
            
            
            arrowComponent.damageAmount = DamageAmount();
            rb.linearVelocity = direction.normalized * arrowForce;  
            
            //Release sound
            //AudioManager.Instance.PlaySoundByName(drawRelease, 2, null);
            
            var arrowColliders = _currentArrow.GetComponents<Collider>();
            foreach (var col in arrowColliders) {
                col.enabled = true;
            }
            
            arrow.name = "Arrow";
            
            //_player.EmitSound(ItemData.soundRange);
            EmitSound(ItemData.soundRange);
        }
        
        public void EmitSound(float soundRange)
        {
            ICommandPlayer emitSoundCommandPlayer = new EmitSoundCommandPlayer(soundRange);
            emitSoundCommandPlayer.Execute(_playerNew);
        }

        /// <summary>
        /// Calculate the damage amount to apply and if it is a critical hit
        /// </summary>
        /// <returns>The damage to apply</returns>
        private float DamageAmount() {
            var damage = ItemData.damage;
            damage += (damage * ItemData.percentageIncrease);
            
            //Critical hit
            var isCriticalHit = UnityEngine.Random.Range(0, 100) < ItemData.criticalHitChance;
            if (isCriticalHit) {
                damage *= 1.5f; 
                //_player.BloodLust();
                _playerController.CallBloodLustCommand();
            }

            return damage; 
        }

        /// <summary>
        /// Reload the bow
        /// </summary>
        private void Reload() {
            _isReloading = true;
            ammoCount = maxAmmoCount;
            // todo backpack
            //if (InventoryManager.Instance.curArrows <= 0) return;
            //    InventoryManager.Instance.ChangeInventoryItemAmount(2,-1);
            _isReloading = false;
        }


        /// <summary>
        /// Placeholder function for aiming down sights
        /// </summary>
        private void AimDownSight() {
            // Implement ADS (Aim Down Sight) logic here
            //Debug.Log("Aiming down sight");
        }
    }
}
