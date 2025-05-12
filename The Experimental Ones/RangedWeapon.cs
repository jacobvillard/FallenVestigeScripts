using Inventory;
using UnityEngine;

/// <summary>
/// Handles ranged weapons in the game [Obsolete]
/// </summary>
public class RangedWeapon : WeaponBase
{
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletForce;
    [SerializeField] private float maxAmmoCount = 5;
    [SerializeField] private float ammoCount;
    [SerializeField] private bool auto;
    private bool _isReloading; 
    private bool _canUse;
    [SerializeField] private bool isChargeWeapon;
    // TODO: [RenameVariables]
    [SerializeField] private bool isChargng;
      
    
    /// <summary>
    /// Log warnings if references are missing
    /// </summary>
    private void Start()
    {
        //Log warnings for missing values
        if (bulletSpawnPoint == null) 
            Debug.LogWarning("Bullet Spawn Point not set");
        if (bulletPrefab == null) 
            Debug.LogWarning("Bullet Prefab not set");
        if (bulletForce == 0)
            Debug.LogWarning("Bullet Force not set");
    }
    
    /// <summary>
    /// Check for input to aim down sight, reload, and shoot
    /// </summary>
    private void LateUpdate() 
    {
        // Handle aiming down sight and reloading
        if (Input.GetKeyDown(InventoryManager.Instance.Ads) && !_isReloading) {
            AimDownSight();
        }
        else if (Input.GetKeyDown(InventoryManager.Instance.Reload) && !_isReloading && ammoCount < maxAmmoCount) {
            Reload();
        }
            
        //Handle shooting
        if (!_isReloading && _canUse) {
            if (auto) {
                //Auto fire
                if (Input.GetKey(InventoryManager.Instance.UseItem) && Time.time >= _attackCoolDown) {
                    AutoFire();
                }
            } 
            else if (isChargeWeapon)
            {
                if (Input.GetKey(InventoryManager.Instance.UseItem) && Time.time >= _attackCoolDown) {
                   ChargeFire();
                }
            }
            else
            {
                //Single fire
                if (Input.GetKeyDown(InventoryManager.Instance.UseItem)) {
                    Use();
                }
            }
        }
    }

    /// <summary>
    /// Charge the weapon
    /// </summary>
    private void ChargeFire()
    {
        if (!_canUse || _isReloading || isChargng) 
        {
            return;
        }
        if (ammoCount <= 0) {
                
            Reload();
        } 
        isChargng = true;
    }

    /// <summary>
    /// Reload the weapon
    /// </summary>
    /// <exception cref="NotImplementedException">Not implemented</exception>
    private void Reload()
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Aim down sight
    /// </summary>
    /// <exception cref="NotImplementedException">Not implemented</exception>
    private void AimDownSight()
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// Fire the weapon at full auto
    /// </summary>
    private void AutoFire() {
        if (Time.time < _attackCoolDown)return;
        Use();
        _attackCoolDown = Time.time + _attackCoolDown; 
    }

    /// <summary>
    /// On use of the weapon
    /// </summary>
    private void Use()
    {
        
    }
}
