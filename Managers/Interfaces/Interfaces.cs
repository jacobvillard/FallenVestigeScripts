using System.Collections;
using UnityEngine;

namespace Managers.Interfaces {

    #region Saveable and Loadable Interfaces

    /// <summary>
    /// Interface for identifying objects
    /// </summary>
    public interface IIdentifiable
    {
        /// <summary>
        /// The ID of the object
        /// </summary>
        string ID { get; }

    }
    
    /// <summary>
    /// Interface for saving data
    /// </summary>
    public interface ISaveable : IIdentifiable
    {
        /// <summary>
        /// Returns the save data as a string
        /// </summary>
        /// <returns></returns>
        string GetSaveDataAsString();

    }
    
    /// <summary>
    /// Interface for loading save data
    /// </summary>
    public interface ILoadable : IIdentifiable
    {
        /// <summary>
        /// This will load the save data from a string
        /// </summary>
        /// <param name="string">The data the want to load</param>
        void LoadSaveDataFromString(string @string);
    }

    #endregion


    #region Interactable interfaces

    /// <summary>
    /// Interface for being interactive
    /// </summary>
    public interface IInteractable {
        void Interact();
        
        
    }
    

    #endregion

    #region Damageable and Killable interfaces

    /// <summary>
    /// Interface for taking damage
    /// </summary>
    public interface IDamageable 
    {
        void Damage(Health health, float amount, Vector3 hitPosition);
    }

    /// <summary>
    /// Interface for being killable
    /// </summary>
    public interface IKillable 
    {
        void Die(Health health);
    }
    
    /// <summary>
    /// Interface for being healed
    /// </summary>
    public interface IHealable 
    {
        void Heal(Health health, float amount);
    }

    #endregion

    #region Command pattern interfaces

    /// <summary>
    /// Interface for the commander pattern
    /// </summary>
    public interface ICommand
    {
        // void Execute(Player player);
        bool Execute();
    }

    #endregion

    #region Inventory interfaces
    
    namespace Inventory
    {
        /// <summary>
        /// an interface for adding items to the inventory
        /// </summary>
        public interface IInventoryItem
        {
            bool AddToInventory();
        }
        
       
    }
    
    /// <summary>
    /// Interface for refreshing keybindings
    /// </summary>
    public interface IRefreshKeybindings
    {
        void RefreshKeybindings();
    }
    
    /// <summary>
    /// Interface for regenerating health
    /// </summary>
    public interface IRegeneratable
    {
        IEnumerator Regenerate(Health health);
    }

    /// <summary>
    /// Interface for immunity frames - currently used by the player but here for future use such as bosses
    /// </summary>
    public interface IImmunity
    {
        IEnumerator ImmunityFrames(Health health, float duration);
    }

    /// <summary>
    /// Interface for being explodable
    /// </summary>
    public interface IExplodable
    {
        void Explode(float explosionRadius, float explosionDamage, LayerMask targetLayers,
                     LayerMask layersToIgnore);
    }

    /// <summary>
    /// Interface for being throwable
    /// </summary>
    public interface IThrowable
    {
        // stuff
    }
    
    /// <summary>
    /// Interface that all skills must implement
    /// </summary>
    public interface ISkill
    {
        /// <summary>
        /// Used to activate skills
        /// </summary>
        /// <param name="player">The player script</param>
        void ApplySkill(Player.Player player);
        /// <summary>
        /// Used to check if a skill can be activated
        /// </summary>
        /// <returns>Whether or not the skill can be activated</returns>
        bool CanApplySkill();
    }
    
    /// <summary>
    /// Command implementation for the player
    /// </summary>
    public interface ICommandPlayer
    {
        /// <summary>
        /// Execute the command
        /// </summary>
        /// <param name="player">The player script</param>
        void Execute(Player.Player player);
    }
    
    #endregion
    
    /// <summary>
    /// Interface for being a damage zone
    /// </summary>
    public interface IDamageZone
    {
        void ApplyDamage(Collider other);
        bool CanApplyDamage(int id);
    }

   
    
}

public class PlayerHealth : MonoBehaviour {
    public int health;

    public void TakeDamage(int damage) {
        health -= damage;
        EventBus.OnHealthChanged(health); // decoupled UI
    }
}

public class HealthUI : MonoBehaviour {
    void OnEnable() {
        EventBus.OnHealthChanged += UpdateHealthDisplay;
    }

    void UpdateHealthDisplay(int newHealth) {
        healthText.text = newHealth.ToString();
    }
}
