using UnityEngine;
using UnityEngine.EventSystems;

namespace SkillTree
{
    /// <summary>
    /// Class to handle the skill tree tool tip on the buttons
    /// </summary>
    public class SkillTreeToolTipBtn : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    
        [SerializeField]private SkillTreeToolTip toolTip;   //Reference to the tool tip
        [SerializeField]private string title;               //Title of the tool tip
        [SerializeField]private string body;                //Body of the tool tip
    
    
        /// <summary>
        ///  Called when the mouse enters the tooltip
        /// </summary>
        /// <param name="eventData"></param>
        public void OnPointerEnter(PointerEventData eventData) {
            toolTip.gameObject.SetActive(true);
            toolTip.UpdateToolTip(title, body);
        }

        /// <summary>
        ///  Called when the mouse leaves the tooltip
        /// </summary>
        /// <param name="eventData"></param>
        public void OnPointerExit(PointerEventData eventData) {
            toolTip.gameObject.SetActive(false);
        }

        /// <summary>
        /// Disable the tooltip
        /// </summary>
        public void DisableToolTip() {
            toolTip.gameObject.SetActive(false);
        }
    }
}
