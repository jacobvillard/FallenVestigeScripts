using System.Collections.Generic;
using System.Linq;
using Inventory;
using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SkillTree
{
    /// <summary>
    /// The SkillTree class is responsible for managing the player's skill tree.
    /// </summary>
    public class SkillTree : MonoBehaviour 
    {
        //References to the player's weapons
        //[SerializeField] private Item bow;
        [SerializeField] private Item pistol;
        [SerializeField] private Item axe;
        [SerializeField] private Item rifle;
        [SerializeField] private Item laserRifle;
        [SerializeField] private Item swissKnife;
        [SerializeField] private Item hammer;
        [SerializeField] private Item shotgun;

        /// <summary>
        /// The number of skill points the player has
        /// </summary>
        public static float skillTreePoints;

        private float _accumulatedSkillTreePoints;
        
        private Player.Player _player;
        private static Health _health;
        private IDamageable _playerDamageBehaviour;
        
        private Dictionary<string, ISkill> _skills;
        
        private Dictionary<string, GameObject> _unlockedButtons = new();
        [SerializeField] private List<GameObject> buttons;
        [SerializeField] private List<string> unlockedSkills;

        /// <summary>
        /// Skills that the player has unlocked
        /// </summary>
        public List<string> UnlockedSkills
        {
            get => unlockedSkills;
            set => unlockedSkills = value;
        }

        /// <summary>
        /// Accumulated skill points
        /// </summary>
        public float AccumalatedSkillTreePoints
        {
            get => _accumulatedSkillTreePoints;
            set => _accumulatedSkillTreePoints = value;
        }

        /// <summary>
        /// Start is called before the first frame update
        /// </summary>
        private void Start() 
        {
            //Get the player controller
            _player = GameManager.Instance.player.GetComponent<Player.Player>();   // Get the Player component from the player
            _health = GameManager.Instance.player.GetComponent<Health>();   // Get the Health component from the player
            _playerDamageBehaviour = _health.GetDamageBehaviour();          // Get the DamageBehaviour from the player Health component

            // Setup the skills
            _skills = new Dictionary<string, ISkill>
            {
                { "BloodLust1", new SetBloodLustSkillValues(5f) },
                { "BloodLust2", new SetBloodLustSkillValues(10f) },
                { "BloodLust3", new SetBloodLustSkillValues(15f) },
                { "ToughAsNails1", new SetToughAsNailsSkillValues(0.05f, _playerDamageBehaviour) },
                { "ToughAsNails2", new SetToughAsNailsSkillValues(0.05f, _playerDamageBehaviour) },
                { "ToughAsNails3", new SetToughAsNailsSkillValues(0.05f, _playerDamageBehaviour) },
                { "IronLungs1", new SetIronLungsSkillValues(0.25f) },
                { "IronLungs2", new SetIronLungsSkillValues(0.25f) },
                { "IronLungs3", new SetIronLungsSkillValues(0.25f) },
                { "UnbreakablePace1", new SetUnbreakablePaceSkillValues(0.3f) },
                { "UnbreakablePace2", new SetUnbreakablePaceSkillValues(0.3f) },
                { "UnbreakablePace3", new SetUnbreakablePaceSkillValues(0.3f) },
                { "RapidHealing1", new SetRapidHealingSkillValues(0.25f, _health) },
                { "RapidHealing2", new SetRapidHealingSkillValues(0.25f, _health) },
                { "RapidHealing3", new SetRapidHealingSkillValues(0.25f, _health) },
                { "SwiftRecovery1", new SetSwiftRecoverySkillValues(0.2f) },
                { "SwiftRecovery2", new SetSwiftRecoverySkillValues(0.2f) },
                { "SwiftRecovery3", new SetSwiftRecoverySkillValues(0.2f) },
                { "SoundSuppression1", new SetSoundSuppressionSkillValues(4, axe, pistol, rifle, laserRifle, swissKnife, hammer, shotgun) },
                { "SoundSuppression2", new SetSoundSuppressionSkillValues(4, axe, pistol, rifle, laserRifle, swissKnife, hammer, shotgun) },
                { "SoundSuppression3", new SetSoundSuppressionSkillValues(4, axe, pistol, rifle, laserRifle, swissKnife, hammer, shotgun) },
                { "CovertExpert1", new SetCovertExpertSkillValues(0.3f) },
                { "CovertExpert2", new SetCovertExpertSkillValues(0.3f) },
                { "CovertExpert3", new SetCovertExpertSkillValues(0.3f) },
                { "SilentSteps1", new SetSilentStepsSkillValues(1f) },
                { "SilentSteps2", new SetSilentStepsSkillValues(1f) },
                { "SilentSteps3", new SetSilentStepsSkillValues(1f) },
                { "EnduringSpirit1", new SetEnduringSpiritSkillValues(10f) },
                { "EnduringSpirit2", new SetEnduringSpiritSkillValues(15f) },
                { "EnduringSpirit3", new SetEnduringSpiritSkillValues(25f) },
                { "FortifiedBody1", new SetFortifiedBodySkillValues(10f, _health) },
                { "FortifiedBody2", new SetFortifiedBodySkillValues(15f, _health) },
                { "FortifiedBody3", new SetFortifiedBodySkillValues(25f, _health) },
                { "CriticalHitChance1", new SetCriticalHitChanceSkillValues(5, axe, pistol, rifle, laserRifle, swissKnife, hammer, shotgun) },
                { "CriticalHitChance2", new SetCriticalHitChanceSkillValues(10, axe, pistol, rifle, laserRifle, swissKnife, hammer, shotgun) },
                { "CriticalHitChance3", new SetCriticalHitChanceSkillValues(15, axe, pistol, rifle, laserRifle, swissKnife, hammer, shotgun) },
                { "HeavyHitter1", new SetHeavyHitterSkillValues(5f, axe, pistol, rifle, laserRifle, swissKnife, hammer, shotgun) },
                { "HeavyHitter2", new SetHeavyHitterSkillValues(5f, axe, pistol, rifle, laserRifle, swissKnife, hammer, shotgun) },
                { "HeavyHitter3", new SetHeavyHitterSkillValues(5f, axe, pistol, rifle, laserRifle, swissKnife, hammer, shotgun) },
                { "PowerStrike1", new SetPowerStrikeSkillValues(5f, axe, swissKnife, hammer) },
                { "PowerStrike2", new SetPowerStrikeSkillValues(5f, axe, swissKnife, hammer) },
                { "PowerStrike3", new SetPowerStrikeSkillValues(5f, axe, swissKnife, hammer) }
            };

            _unlockedButtons = new Dictionary<string, GameObject>
            {
                { "PowerStrike1", buttons[0]},
                { "PowerStrike2", buttons[1]},
                { "PowerStrike3", buttons[2]},
                { "HeavyHitter1", buttons[3]},
                { "HeavyHitter2", buttons[4]},
                { "HeavyHitter3", buttons[5]},
                { "CriticalHitChance1", buttons[6]},
                { "CriticalHitChance2", buttons[7]},
                { "CriticalHitChance3", buttons[8]},
                { "BloodLust1", buttons[9]},
                { "BloodLust2", buttons[10]},
                { "BloodLust3", buttons[11]},
                { "SilentSteps1", buttons[12]},
                { "SilentSteps2", buttons[13]},
                { "SilentSteps3", buttons[14]},
                { "CovertExpert1", buttons[15]},
                { "CovertExpert2", buttons[16]},
                { "CovertExpert3", buttons[17]},
                { "SoundSuppression1", buttons[18]},
                { "SoundSuppression2", buttons[19]},
                { "SoundSuppression3", buttons[20]},
                { "EnduringSpirit1", buttons[21]},
                { "EnduringSpirit2", buttons[22]},
                { "EnduringSpirit3", buttons[23]},
                { "IronLungs1", buttons[24]},
                { "IronLungs2", buttons[25]},
                { "IronLungs3", buttons[26]},
                { "UnbreakablePace1", buttons[27]},
                { "UnbreakablePace2", buttons[28]},
                { "UnbreakablePace3", buttons[29]},
                { "SwiftRecovery1", buttons[30]},
                { "SwiftRecovery2", buttons[31]},
                { "SwiftRecovery3", buttons[32]},
                { "FortifiedBody1", buttons[33]},
                { "FortifiedBody2", buttons[34]},
                { "FortifiedBody3", buttons[35]},
                { "RapidHealing1", buttons[36]},
                { "RapidHealing2", buttons[37]},
                { "RapidHealing3", buttons[38]},
                { "ToughAsNails1", buttons[39]},
                { "ToughAsNails2", buttons[40]},
                { "ToughAsNails3", buttons[41]}
            };
        }

        /// <summary>
        /// Subtract a skill point and inform the InventoryManager
        /// </summary>
        private void SubtractSkillPoints() 
        {
            skillTreePoints--;
            InventoryManager.Instance.UpdateSkillPointsText();
        }

        /// <summary>
        /// Activates a skill by name if the player has enough skill points
        /// </summary>
        /// <param name="skillName">The name of the skill to activate</param>
        public void ApplySkillByName(string skillName)
        {
            ISkill skill = GetSkillByName(skillName);
            
            if (skill != null && skill.CanApplySkill())
            {
                skill.ApplySkill(_player);
                _accumulatedSkillTreePoints++;
                unlockedSkills.Add(skillName);
                SubtractSkillPoints();
            }
        }

        /// <summary>
        /// Checks if string entered matches a skill and returns the skill
        /// </summary>
        /// <param name="skillName">The string of the skill entered</param>
        /// <returns>The ISkill of the skill</returns>
        private ISkill GetSkillByName(string skillName)
        {
            if (_skills.TryGetValue(skillName, out ISkill skill))
            {
                return skill;
            }
            else
            {
                Debug.LogError($"Unknown skill: {skillName}");
                return null;
            }
        }

        /// <summary>
        /// Activates a button by name
        /// </summary>
        public void ApplyButtonByName()
        {
            foreach (var i in unlockedSkills)
            {
                var button = GetButtonByName(i);
                var skillTreeButton = button.GetComponent<SkillTreeButton>();
                skillTreeButton.IsEnabled = true;
            }
        }
        
        /// <summary>
        /// Checks if string entered matches a button gameobject and returns the button
        /// </summary>
        /// <param name="buttonName">The string of the button</param>
        /// <returns>The button gameobject</returns>
        private GameObject GetButtonByName(string buttonName)
        {
            if (_unlockedButtons.TryGetValue(buttonName, out GameObject button))
            {
                //Debug.Log(button);
                return button;
            }
            else
            {
                Debug.LogError($"Unknown button: {buttonName}");
                return null;
            }
        }
    }
}