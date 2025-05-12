using Inventory.Deprecated;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;
using UnityEngine.Rendering.HighDefinition;

//Namespace for the inventory
namespace Inventory {
    /// <summary>
    /// Obsolete class for the inventory wheel that generates the wheel procedurally
    /// </summary>
    public class InventoryWheel : MonoBehaviour {
        
        /// <summary>
        /// The prefab of an inventory wheel button 
        /// </summary>
        public GameObject buttonPrefab;
        
        /// <summary>
        /// background blur
        /// </summary>
        public GameObject blur;
        
        /// <summary>
        /// The number of buttons in the wheek
        /// </summary>
        [Tooltip("Number of buttons")]
        public int numberOfSegments = 8; 
        
        /// <summary>
        /// The radius the buttons are placed at
        /// </summary>
        [Tooltip("Radius that  the segments are placed")]
        public float radius = 300f; 
        
        /// <summary>
        /// The initial rotation of the first button
        /// </summary>
        [Tooltip("Initial rotation of the first button")]
        public float rotation = 360f; 
        
        /// <summary>
        /// A reference to the canvas
        /// </summary>
        public Canvas canvas;

        private void Start()
        {
            
            //Check references are set
            if (buttonPrefab == null) {
                Debug.LogWarning("Button Prefab is missing");
            }
            if (canvas == null) {
                Debug.LogWarning("Canvas Reference is missing");
            }
            
            //Ensure theres enough buttons to accomodate the item list
            //if (InventoryManager.Instance.GetItemList().Count > numberOfSegments ) {
            //    Debug.LogWarning("Number of Segments is not enough to accomodate all items");
            //}
            //else {
            //    GenerateWheel();
            //}
            
            //Hide the inventory wheel
            gameObject.SetActive(false);
        
        }
    
        /// <summary>
        /// Generate Inventory Wheel Procedurally
        /// </summary>
        private void GenerateWheel()
        {
            
            //Angle between each button
            var angleStep = 360f / numberOfSegments;
        
            for (var i = 0; i < numberOfSegments; ++i) {
                
                //Local var for inv manager
                var invManager = InventoryManager.Instance;
                
                //Calculates Position, inspired by https://unitytipsandtricks.blogspot.com/2013/08/procedural-meshes-circles.html(20/09/2024)
                var position = Quaternion.AngleAxis(angleStep * (i), Vector3.back) * Vector3.up * radius;
            
                //Instantiation
                var newButton = Instantiate(buttonPrefab, canvas.transform);
                newButton.transform.parent = transform;
            
                //Position
                var rectTransform = newButton.GetComponent<RectTransform>();
                rectTransform.localPosition = new Vector3(position.x, position.y, 0); 
            
                //Rotation
                rectTransform.rotation = Quaternion.Euler(0, 0,  rotation - angleStep * i);
            
                //if(i > invManager.itemList.Count) return;
                
                //Sets the button's item reference 
                var btnScript = newButton.GetComponent<WeaponWheelBtn>();
                //btnScript.item = invManager.itemList[i];
                
                //Sets the button's sprite icon
                //newButton.transform.GetChild(0).GetComponentInChildren<Image>().sprite = invManager.itemList[i].spriteIcon;
                
                //Sets the button's sprite rotation
                newButton.transform.GetChild(0).transform.rotation = Quaternion.Euler(0, 0,   -newButton.transform.rotation.z);
                
                //Sets the button's sprite transparency
                //newButton.transform.GetChild(0).GetComponent<Image>().color = invManager.iconGreyedOut;
                
                //Add to a list in inventory manager
                //invManager.buttons.Add(btnScript);
            }

            
        }    
        

    }
}
