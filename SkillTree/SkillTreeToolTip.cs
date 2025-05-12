using TMPro;
using UnityEngine;

namespace SkillTree
{
    /// <summary>
    /// Class to handle the skill tree tool tip
    /// </summary>
    public class SkillTreeToolTip : MonoBehaviour {
    
        //References
        [SerializeField] private TextMeshProUGUI skillName;
        [SerializeField] private TextMeshProUGUI skillBody;

        private void Start() {
            //Check for missing references
            if(skillName == null || skillBody == null) {
                Debug.LogError("Skill tree tool tip is missing a reference");
            }
        
            //Turn off the tool tip
            gameObject.SetActive(false);
        }
    

        /// <summary>
        /// Updates the tool tip with the new title and body
        /// </summary>
        /// <param name="title"></param>
        /// <param name="body"></param>
        public void UpdateToolTip(string title, string body) {
            skillName.text = title;
            skillBody.text = body;
        }
    }
}
