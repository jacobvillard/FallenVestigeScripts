using System;
using System.Collections;
using System.Collections.Generic;
using Inventory;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts 
{
    /// <summary>
    /// Save component for the skill tree
    /// </summary>
    public class SkillTreeSaveComponent : BaseSaveComponent
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private SkillTreeSaveData myData = new SkillTreeSaveData();

        private SkillTree.SkillTree _skillTree;
        
        /// <summary>
        /// On start we get the skill tree component
        /// </summary>
        private void Start()
        {
            _skillTree = GetComponentInParent<SkillTree.SkillTree>();
        }
        
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of save data</param>
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<SkillTreeSaveData>(String);
            
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        [Button]
        public void LoadSaveData() 
        {
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Waits for the end of the frame to load the data
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitToLoad()
        {
            yield return new WaitForEndOfFrame();
            
            if (_skillTree != null)
            {
                SkillTree.SkillTree.skillTreePoints = myData.spentSkillTreePoints;
                
                foreach (var skill in myData.unlockedSkills)
                {
                    _skillTree.ApplySkillByName(skill);
                }
            }

            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.CurrentXp = myData.currentExperiencePoints;
                InventoryManager.Instance.NextSkillPointThreshold = myData.nextSkillPointThreshold;
                InventoryManager.Instance.XpIncrementPerSkillPoint = myData.experiencePointsIncrementPerSkillPoint;
                InventoryManager.Instance.UpdateSkillPointsText();
            }
            
            _skillTree.ApplyButtonByName();
        }

        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself()
        {
            var hasChanged = false;
            foreach (var value in myData.GetType().GetFields())
            {
                if (value.GetValue(myData) != null)
                {
                    hasChanged = true;
                }
                
            }

            //Return if nothing has changed
            if (!hasChanged) 
            {
                return;
            }
            
            // APPLY
            if (_skillTree != null)
            {
                myData.unlockedSkills = _skillTree.UnlockedSkills;
                myData.spentSkillTreePoints = _skillTree.AccumalatedSkillTreePoints;
                myData.spentSkillTreePoints += SkillTree.SkillTree.skillTreePoints;
            }

            if (InventoryManager.Instance != null)
            {
                myData.currentExperiencePoints = InventoryManager.Instance.CurrentXp;
                myData.nextSkillPointThreshold = InventoryManager.Instance.NextSkillPointThreshold;
                myData.experiencePointsIncrementPerSkillPoint = InventoryManager.Instance.XpIncrementPerSkillPoint;
            }
            
            //Add myself to the save manager
            SaveManager.Instance.AddNotSceneDependantSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class SkillTreeSaveData
        {
            /// <summary>
            /// The list of unlocked skills
            /// </summary>
            public List<string> unlockedSkills;
            
            /// <summary>
            /// Spent skill tree points
            /// </summary>
            public float spentSkillTreePoints;
            
            /// <summary>
            /// Current experience points
            /// </summary>
            public int currentExperiencePoints;
            
            /// <summary>
            /// Next skill point threshold
            /// </summary>
            public int nextSkillPointThreshold;
            
            /// <summary>
            /// Experience points increment per skill point
            /// </summary>
            public int experiencePointsIncrementPerSkillPoint;
        }
        
        /// <summary>
        /// Returns the save data as a string
        /// </summary>
        /// <returns></returns>
        public override string GetSaveDataAsString()
        {
            SaveDataAboutMyself();
            Debug.Log("Returning data " + myData + " will be sent as " + JsonUtility.ToJson(myData));
            return JsonUtility.ToJson(myData);
        }
        
    }
}