using Managers;
using Managers.Interfaces;
using UnityEngine;

namespace SkillTree
{
    #region StealthSkills
    
    /// <summary>
    /// SoundSuppression skill that reduces the player's weapon sound
    /// </summary>
    public class SetSoundSuppressionSkillValues : ISkill
    {
        private readonly int _amount;
        private readonly Item _axe;
        private readonly Item _pistol;
        private readonly Item _rifle;
        private readonly Item _laserRifle;
        private readonly Item _swissKnife;
        private readonly Item _hammer;
        private readonly Item _shotgun;

        /// <summary>
        /// Initialises the SoundSuppression skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        /// <param name="axe">The axe Item</param>
        /// <param name="pistol">The pistol Item</param>
        /// <param name="rifle">The rifle Item</param>
        /// <param name="laserRifle">The laserRifle Item</param>
        /// <param name="swissKnife">The swissKnife Item</param>
        /// <param name="hammer">The hammer Item</param>
        /// <param name="shotgun">The shotgun Item</param>
        public SetSoundSuppressionSkillValues(int amount, Item axe, Item pistol, Item rifle, Item laserRifle, Item swissKnife, Item hammer, Item shotgun)
        {
            _amount = amount;
            _axe = axe;
            _pistol = pistol;
            _rifle = rifle;
            _laserRifle = laserRifle;
            _swissKnife = swissKnife;
            _hammer = hammer;
            _shotgun = shotgun;
        }

        /// <summary>
        /// Applies the SoundSuppression skill to the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void ApplySkill(Player.Player player)
        {
            #if !UNITY_EDITOR
            _axe.soundRange -= _amount;
            _pistol.soundRange -= _amount;
            _rifle.soundRange -= _amount;
            _laserRifle.soundRange -= _amount;
            _swissKnife.soundRange -= _amount;
            _hammer.soundRange -= _amount;
            _shotgun.soundRange -= _amount;
            #endif
            
            Debug.Log($"Reduced the player's weapon(s) sound by {_amount}");
        }

        /// <summary>
        /// Checks if the SoundSuppression skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }
    
    /// <summary>
    /// CovertExpert skill that increases the player's crouched movement speed
    /// </summary>
    public class SetCovertExpertSkillValues : ISkill
    {
        private readonly float _amount;
        
        /// <summary>
        /// Initialises the CovertExpert skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        public SetCovertExpertSkillValues(float amount)
        {
            _amount = amount;
        }
        
        /// <summary>
        /// Applies the CovertExpert skill to the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void ApplySkill(Player.Player player)
        {
            player.CrouchSpeed += _amount;
            Debug.Log($"Increased the player's crouched movement speed by {_amount}");
        }

        /// <summary>
        /// Checks if the CovertExpert skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }
    
    /// <summary>
    /// SilentSteps skill that reduces the player's detection range when sprinting
    /// </summary>
    public class SetSilentStepsSkillValues : ISkill
    {
        private readonly float _amount;
        
        /// <summary>
        /// Initialises the SilentSteps skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        public SetSilentStepsSkillValues(float amount)
        {
            _amount = amount;
        }
        
        /// <summary>
        /// Applies the SilentSteps skill to the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void ApplySkill(Player.Player player)
        {
            player.SprintSoundRange -= _amount;
            Debug.Log($"Reduced the player's detection range when sprinting by {_amount}");
        }

        /// <summary>
        /// Checks if the SilentSteps skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }
    
    #endregion
}
