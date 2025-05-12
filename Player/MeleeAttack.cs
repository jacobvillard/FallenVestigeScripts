using System;
using Managers;
using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Handles the Melee attack of the player
/// </summary>
public class MeleeAttack: MonoBehaviour 
{
    private float _damage = 100f;
    private bool _meleeAttackInProgress;
    private BoxCollider _meleeWeaponCollider;
    
    private bool _isAnimationPlaying;
    private Animation _anim;
    
    [Header("Melee Weapon Scriptable Object")]
    [SerializeField] private Item meleeWeapon;

    /// <summary>
    /// Grabs the damage value from the scriptable object
    /// </summary>
    private void Start()
    {
        _damage = meleeWeapon.damage;
        _meleeWeaponCollider = GetComponent<BoxCollider>();
        _meleeWeaponCollider.enabled = false;
        _anim = gameObject.GetComponent<Animation>();
    }

    /// <summary>
    /// Manages the animation flag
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
    /// Animation event triggered when the melee attack starts
    /// </summary>
    public void StartMeleeAttack()
    {
        _meleeAttackInProgress = true;
        _meleeWeaponCollider.enabled = true;
        Debug.Log("Melee attack started");

        
    }
    
    /// <summary>
    /// Animation event triggered when the melee attack ends
    /// </summary>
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
    /// Handles the collision of the melee weapon with other objects
    /// </summary>
    /// <param name="other">The object that was hit by the melee weapon</param>
    private void OnTriggerEnter(Collider other)
    {
        if (_meleeAttackInProgress && other.gameObject.layer != 6 && _isAnimationPlaying)
        {
            var health = other.gameObject.GetComponent<Health>();
            if (health != null)
            {
                health.Damage(_damage, other.transform.position);
            }
        }
    }
}