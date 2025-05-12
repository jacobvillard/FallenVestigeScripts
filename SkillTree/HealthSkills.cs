using Behaviours;
using Managers;
using Managers.Interfaces;
using UnityEngine;

namespace SkillTree
{
    #region HealthSkills
    
    /// <summary>
    /// ToughAsNails skill that reduces the player's incoming damage
    /// </summary>
    public class SetToughAsNailsSkillValues : ISkill
    {
        private readonly float _amount;
        private readonly IDamageable _playerDamageBehaviour;

        /// <summary>
        /// Initialises the ToughAsNails skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        /// <param name="playerDamageBehaviour">The damage behaviour that the player's Health script implements</param>
        public SetToughAsNailsSkillValues(float amount, IDamageable playerDamageBehaviour)
        {
            _amount = amount;
            _playerDamageBehaviour = playerDamageBehaviour;
        }
        
        /// <summary>
        /// Applies the ToughAsNails skill to the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void ApplySkill(Player.Player player)
        {
            Debug.Log("Current Player Damage Behaviour" + _playerDamageBehaviour);
            
            if (_playerDamageBehaviour is PlayerDamageBehaviour playerDamageBehaviour) 
            {
                playerDamageBehaviour.ToughAsNailsModifier += _amount;
            }
            Debug.Log($"Reduced the player's incoming damage by {_amount}");
        }

        /// <summary>
        /// Checks if the ToughAsNails skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }
    
    /// <summary>
    /// RapidHealing skill that increases the player's health regeneration speed
    /// </summary>
    public class SetRapidHealingSkillValues : ISkill
    {
        private readonly float _amount;
        private readonly Health _health;
        
        /// <summary>
        /// Initialises the RapidHealing skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        /// <param name="health">The Health component of the Player</param>
        public SetRapidHealingSkillValues(float amount, Health health)
        {
            _amount = amount;
            _health = health;
        }
        
        /// <summary>
        /// Applies the RapidHealing skill to the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void ApplySkill(Player.Player player)
        {
            _health.HealthRegenerationInterval -= _amount;
            Debug.Log($"Increased the player's health regen speed by {_amount}");
        }
        
        /// <summary>
        /// Checks if the RapidHealing skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }

    /// <summary>
    /// FortifiedBody skill that increases the player's max health
    /// </summary>
    public class SetFortifiedBodySkillValues : ISkill
    {
        private readonly float _amount;
        private readonly Health _health;
        
        /// <summary>
        /// Initialises the FortifiedBody skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        /// <param name="health">The Health component of the Player</param>
        public SetFortifiedBodySkillValues(float amount, Health health)
        {
            _amount = amount;
            _health = health;
        }

        /// <summary>
        /// Applies the FortifiedBody skill to the player
        /// </summary>
        /// <param name="player"></param>
        public void ApplySkill(Player.Player player)
        {
            _health.MaxHealth += _amount;
            _health.Heal(_amount);
            Debug.Log($"Increased the player's max health by {_amount}");
        }

        /// <summary>
        /// Checks if the FortifiedBody skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }
    
    #endregion
}