using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace SkillTree
{
    /// <summary>
    /// Class for the skill tree buttons
    /// </summary>
    public class SkillTreeButton : MonoBehaviour 
    {
        //List of buttons
        [SerializeField] private List<GameObject> btns = new ();
        [SerializeField] private bool isEnabled;

        /// <summary>
        /// Function to set the button to enabled or disabled
        /// </summary>
        public bool IsEnabled
        {
            get => isEnabled;
            set => isEnabled = value;
        }

        /// <summary>
        /// When the button is turned on, check if the button has been enabled in a previous save
        /// </summary>
        private void OnEnable()
        {
            if (isEnabled)
            {
                //Debug.Log("It's happening");
                UnlockNextButton();
            }
        }

        /// <summary>
        /// When the button is clicked, check if there are skill points available
        /// </summary>
        public void AttemptToUnlockNextBtn() 
        {
            if (SkillTree.skillTreePoints > 0) 
            {
                UnlockNextButton();
            }
        }

        /// <summary>
        /// Unlock the next button
        /// </summary>
        private void UnlockNextButton()
        {
            Debug.Log("Skill points available");
            foreach (var btn in btns) 
            {
                btn.SetActive(true);
            }
            
            var button = gameObject.GetComponent<Button>();
            button.interactable = false;
            var toolTipBtn = gameObject.GetComponent<SkillTreeToolTipBtn>();
            toolTipBtn.DisableToolTip();
        }
    }
}
