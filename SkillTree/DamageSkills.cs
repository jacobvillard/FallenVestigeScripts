using Managers;
using Managers.Interfaces;
using UnityEngine;

namespace SkillTree
{
    #region DamageSkills
    
    /// <summary>
    /// BloodLust skill that increases the player's stamina and health on critical hit
    /// </summary>
    public class SetBloodLustSkillValues : ISkill
    {
        private readonly float _amount;

        /// <summary>
        /// Initialises the BloodLust skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        public SetBloodLustSkillValues(float amount)
        {
            _amount = amount;
        }
        
        /// <summary>
        /// Applies the BloodLust skill to the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void ApplySkill(Player.Player player)
        {
            player.StaminaGainForBloodLust = _amount;
            player.HealthGainForBloodLust = _amount;
            Debug.Log($"Increased the player's stamina and health gain for blood lust to {_amount}");
        }

        /// <summary>
        /// Checks if the BloodLust skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }
    
    /// <summary>
    /// CriticalHitChance skill that increases the player's critical hit chance
    /// </summary>
    public class SetCriticalHitChanceSkillValues : ISkill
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
        /// Initialises the CriticalHitChance skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        /// <param name="axe">The axe Item</param>
        /// <param name="pistol">The pistol Item</param>
        /// <param name="rifle">The rifle Item</param>
        /// <param name="laserRifle">The laserRifle Item</param>
        /// <param name="swissKnife">The swissKnife Item</param>
        /// <param name="hammer">The hammer Item</param>
        /// <param name="shotgun">The shotgun Item</param>
        public SetCriticalHitChanceSkillValues(int amount, Item axe, Item pistol, Item rifle, Item laserRifle, Item swissKnife, Item hammer, Item shotgun)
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
        /// Applies the CriticalHitChance skill to the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void ApplySkill(Player.Player player)
        {
            #if !UNITY_EDITOR
            _axe.criticalHitChance = _amount;
            _pistol.criticalHitChance = _amount;
            _rifle.criticalHitChance = _amount;
            _laserRifle.criticalHitChance = _amount;
            _swissKnife.criticalHitChance = _amount;
            _hammer.criticalHitChance = _amount;
            _shotgun.criticalHitChance = _amount;
            #endif
            Debug.Log($"Increased the player's critical hit chance to {_amount}");
        }

        /// <summary>
        /// Checks if the CriticalHitChance skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }

    /// <summary>
    /// HeavyHitterSkill that increases the player's ranged weapon damage
    /// </summary>
    public class SetHeavyHitterSkillValues : ISkill
    {
        private readonly float _amount;
        private readonly Item _axe;
        private readonly Item _pistol;
        private readonly Item _rifle;
        private readonly Item _laserRifle;
        private readonly Item _swissKnife;
        private readonly Item _hammer;
        private readonly Item _shotgun;

        /// <summary>
        /// Initialises the HeavyHitter skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        /// <param name="axe">The axe Item</param>
        /// <param name="pistol">The pistol Item</param>
        /// <param name="rifle">The rifle Item</param>
        /// <param name="laserRifle">The laserRifle Item</param>
        /// <param name="swissKnife">The swissKnife Item</param>
        /// <param name="hammer">The hammer Item</param>
        /// <param name="shotgun">The shotgun Item</param>
        public SetHeavyHitterSkillValues(float amount, Item axe, Item pistol, Item rifle, Item laserRifle, Item swissKnife, Item hammer, Item shotgun)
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
        /// Applies the HeavyHitter skill to the player
        /// </summary>
        /// <param name="player">The player script</param>
        public void ApplySkill(Player.Player player)
        {
            #if !UNITY_EDITOR
            _pistol.damage += _amount;
            _rifle.damage += _amount;
            _laserRifle.damage += _amount;
            _swissKnife.damage += _amount;
            _hammer.damage += _amount;
            _shotgun.damage += _amount;
            #endif
            Debug.Log($"Increased the player's ranged weapon damage by {_amount}");
        }

        /// <summary>
        /// Checks if the HeavyHitter skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }

    /// <summary>
    /// PowerStrike skill that increases the player's melee weapon damage
    /// </summary>
    public class SetPowerStrikeSkillValues : ISkill
    {
        private readonly float _amount;
        private readonly Item _axe;
        private readonly Item _swissKnife;
        private readonly Item _hammer;

        /// <summary>
        /// Initialises the PowerStrike skill with the wanted params
        /// </summary>
        /// <param name="amount">The amount that the skill applies</param>
        /// <param name="axe">The axe Item</param>
        /// <param name="swissKnife">The swissKnife Item</param>
        /// <param name="hammer">The hammer Item</param>
        public SetPowerStrikeSkillValues(float amount, Item axe, Item swissKnife, Item hammer)
        {
            _amount = amount;
            _axe = axe;
            _swissKnife = swissKnife;
            _hammer = hammer;
        }
        
        /// <summary>
        /// Applies the PowerStrike skill to the player
        /// </summary>
        /// <param name="player"></param>
        public void ApplySkill(Player.Player player)
        {
            #if !UNITY_EDITOR
            _axe.damage += _amount;
            #endif
            Debug.Log($"Increased the player's melee weapon damage by {_amount}");
        }

        /// <summary>
        /// Checks if the PowerStrike skill can be applied
        /// </summary>
        /// <returns>Whether the skill can be applied</returns>
        public bool CanApplySkill()
        {
            return SkillTree.skillTreePoints > 0;
        }
    }
    
    #endregion
}