using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// The base class for all weapons [Obsolete]
/// </summary>
public class WeaponBase : MonoBehaviour, IInteractable
{
    // TODO: [RenameVariables]
    protected float _damage;
    protected float _attackCoolDown;
    protected float reloadTime;
    protected bool _canPickUp;
    protected bool _canAutoAttack;
   
    [SerializeField] protected Item item;

    /// <summary>
    /// Applies damage
    /// </summary>
    /// <param name="amount">The amount of damage to apply</param>
    /// <exception cref="NotImplementedException">Not implemented</exception>
    protected void Damage(float amount)
    {
        throw new System.NotImplementedException();
    }

    /// <summary>
    /// On interact, call the interact method
    /// </summary>
    /// <exception cref="NotImplementedException">Not implemented</exception>
    public void Interact()
    {
        throw new System.NotImplementedException();
    }
}

