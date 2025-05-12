using System.Collections;
using System.Collections.Generic;
using Managers;
using UnityEngine;

/// <summary>
/// Handles the melee weapon logic [Obsolete]
/// </summary>
public class Melee2 : WeaponBase
{
    // TODO: [RenameVariables]
    private float _damage = 100f;
    private bool _meleeAttackInProgress;
    private BoxCollider _meleeWeaponCollider;
        
    private bool _isAnimationPlaying;
    private Animation _anim;
    [Header("Melee Weapon Scriptable Object")]
    [SerializeField] private Item meleeWeapon;
    
    /// <summary>
    /// Sets the damage and grabs the box collider and animation component
    /// </summary>
    private void Start()
    {
        _damage = meleeWeapon.damage;
        _meleeWeaponCollider = GetComponent<BoxCollider>();
        _meleeWeaponCollider.enabled = false;
        _anim = gameObject.GetComponent<Animation>();
    }
    
    /// <summary>
    /// Set the animation flag
    /// </summary>
    private void Update()
    {
        if (_anim.isPlaying)
        {
            _isAnimationPlaying = true;
        }
        else if (!_anim.isPlaying)
        {
            _isAnimationPlaying = false;
        }
        
    }
    
    /// <summary>
    /// Start the melee attack
    /// </summary>
    public void StartMeleeAttack()
    {
        _meleeAttackInProgress = true;
        _meleeWeaponCollider.enabled = true;
        Debug.Log("Melee attack started");
    }
    
    // End the melee attack
    public void EndMeleeAttack()
    {
        _meleeWeaponCollider.enabled = false;
        _meleeAttackInProgress = false;
        Debug.Log("Melee attack ended");
        
        if (!_anim.isPlaying)
        {
            _isAnimationPlaying = false;
        }
    }

    /// <summary>
    /// On collision with the melee weapon, apply damage to the object
    /// </summary>
    /// <param name="other">The collider that has been collided with</param>
    private void OnTriggerEnter(Collider other)
    {
        if (_meleeAttackInProgress && other.gameObject.layer != 6 && _isAnimationPlaying)
        {
            //Debug.Log("Attack hit something:" + other.gameObject.name);
            Damage( _damage);
        }
    }
}
