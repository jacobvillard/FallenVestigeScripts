using Managers;
using Managers.Interfaces;
using UnityEngine;

namespace SkillTree
{
    #region StaminaSkills    
    
    /// <summary>
    /// IronLungs skill that decreases the player's stamina drain value
    /// </summary>
    public class SetIronLungsSkillValues : ISkill
    {
        private readonly float _amount;
        
        /// <summary>
        /// Initialises the IronLungs skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        public SetIronLungsSkillValues(float amount)
        {
            _amount = amount;
        }
        
        /// <summary>
        /// Applies the IronLungs skill to the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void ApplySkill(Player.Player player)
        {
            player.SprintStaminaDrainValue -= _amount;
            Debug.Log($"Decreased the player's stamina drain value by {_amount}");
        }

        /// <summary>
        /// Checks if the IronLungs skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }
    
    /// <summary>
    /// UnbreakablePace skill that increases the player's sprint speed
    /// </summary>
    public class SetUnbreakablePaceSkillValues : ISkill
    {
        private readonly float _amount;
        
        /// <summary>
        /// Initialises the UnbreakablePace skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        public SetUnbreakablePaceSkillValues(float amount)
        {
            _amount = amount;
        }
        
        /// <summary>
        /// Applies the UnbreakablePace skill to the player
        /// </summary>
        /// <param name="player">THe player script</param>
        public void ApplySkill(Player.Player player)
        {
            player.SprintSpeed += _amount;
            Debug.Log($"Increased the player's sprint speed by {_amount}");
        }
        
        /// <summary>
        /// Checks if the UnbreakablePace skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }
    
    /// <summary>
    /// SwiftRecovery skill that increases the player's stamina regen speed
    /// </summary>
    public class SetSwiftRecoverySkillValues : ISkill
    {
        private readonly float _amount;
        
        /// <summary>
        /// Initialises the SwiftRecovery skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        public SetSwiftRecoverySkillValues(float amount)
        {
            _amount = amount;
        }
        
        /// <summary>
        /// Applies the SwiftRecovery skill to the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void ApplySkill(Player.Player player)
        {
            player.StaminaRegenSpeed += _amount;
            Debug.Log($"Increased the player's stamina regen speed by {_amount}");
        }

        /// <summary>
        /// Checks if the SwiftRecovery skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }
    
    /// <summary>
    /// EnduringSpirit skill that increases the player's max stamina
    /// </summary>
    public class SetEnduringSpiritSkillValues : ISkill
    {
        private readonly float _amount;
        
        /// <summary>
        /// Initialises the EnduringSpirit skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        public SetEnduringSpiritSkillValues(float amount)
        {
            _amount = amount;
        }
        
        /// <summary>
        /// Applies the EnduringSpirit skill to the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void ApplySkill(Player.Player player)
        {
            player.MaxStamina += _amount;
            Debug.Log($"Increased the player's max stamina by {_amount}");
        }
        
        /// <summary>
        /// Checks if the EnduringSpirit skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }
    
    #endregion
}