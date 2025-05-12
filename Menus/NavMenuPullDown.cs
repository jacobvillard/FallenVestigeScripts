using UnityEngine;

// namespace Inventory
namespace Inventory
{
    /// <summary>
    /// Handles the pull down animation of the navigation menu
    /// </summary>
    public class NavMenuPullDown : MonoBehaviour {
        
        /// <summary>
        /// The transform of the panel
        /// </summary>
        public RectTransform panelTransform; 
        
        /// <summary>
        /// The position the panel is revealed at
        /// </summary>
        public float revealPosition = -75f; 
        
        /// <summary>
        /// The position the panel is hidden at
        /// </summary>
        public float hiddenPosition = 0f; 
        
        /// <summary>
        /// The speed of the panel
        /// </summary>
        public float speed = 300f; 
        
        /// <summary>
        /// The threshold for revealing the panel
        /// </summary>
        public float hoverThreshold = 50f; 

        //If the panel is being hovered over
        private bool isHovering; 

        private void Update() {
            var targetPosition = panelTransform.localPosition;
        
            //Check if the mouse is hovering over the top of the screen
            if (Input.mousePosition.y >= Screen.height - hoverThreshold) {
                isHovering = true; 
            }
            else {
                isHovering = false;
            }
        
            //Set the target position based on the hover state
            targetPosition.y = isHovering ? revealPosition : hiddenPosition;
        
            //Move the panel towards the target position
            panelTransform.localPosition = Vector3.MoveTowards(
                panelTransform.localPosition, 
                targetPosition, 
                speed * Time.deltaTime
            );
        }
    }
}
