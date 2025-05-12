using UnityEngine;
using UnityEngine.UI;

namespace UI {
    /// <summary>
    /// Dynamically size the height based upon children and spacing
    /// </summary>
    public class DynamicSizing : MonoBehaviour {
    
        //Private fields
        private float _childRectTransformHeight;
        private float _paddingTop;
        private float _paddingBottom;
        private float _childSpacing;
        private RectTransform _rectTransform;
        private VerticalLayoutGroup _verticalLayoutGroup;

        [SerializeField]private bool useAllChildren;
    
        /// <summary>
        /// Grabs the relevant components and sets the padding and spacing, setting the rect of a child if applicable
        /// </summary>
        private void Awake() {
            _verticalLayoutGroup = GetComponent<VerticalLayoutGroup>();
            _rectTransform = GetComponent<RectTransform>();
            _paddingTop = _verticalLayoutGroup.padding.top;
            _paddingBottom = _verticalLayoutGroup.padding.bottom;
            _childSpacing = _verticalLayoutGroup.spacing;
            
            //If there is a child, get the height and set it to _childRectTransformHeight
            if (transform.childCount > 0)_childRectTransformHeight = transform.GetChild(0).GetComponent<RectTransform>().sizeDelta.y;
        }

        /// <summary>
        /// On enable, adjust the scroll rect height
        /// </summary>
        private void OnEnable() {
            //Adjust the scroll rect height
            if(useAllChildren)AdjustScrollRectHeightIndividual();
            else AdjustScrollRectHeight();
        }

        /// <summary>
        /// Validate all the components are present
        /// </summary>
        /// <returns>True if transforms exist</returns>
        private bool ValidateAllComponents() {
            if (transform.childCount == 0)return true;
            var firstChildRectTransform = transform.GetChild(0).GetComponent<RectTransform>();
            if(firstChildRectTransform == null)return true;
            if (_childRectTransformHeight == 0)_childRectTransformHeight = transform.GetChild(0).GetComponent<RectTransform>().sizeDelta.y;
            return _rectTransform == null;
        }

        /// <summary>
        /// Adjust the scroll rect height based upon the children
        /// </summary>
        private void AdjustScrollRectHeight() {
            if (ValidateAllComponents()) return;
        
            //Calculate the total height
            var totalHeight = _paddingTop + _paddingBottom + (_childSpacing + _childRectTransformHeight) * transform.childCount;
            _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, totalHeight );
        }
        
        /// <summary>
        /// Adjust the scroll rect height based upon the children but individually
        /// </summary>
        public void AdjustScrollRectHeightIndividual() {
            //if (ValidateAllComponents()) return;
        
            //Calculate the total height
            var totalHeight = _paddingTop + _paddingBottom;
            foreach (Transform child in transform) {
                totalHeight += _childSpacing + child.GetComponent<RectTransform>().sizeDelta.y;
            }
            
            if(_rectTransform == null) _rectTransform = GetComponent<RectTransform>();
            Debug.Log(_rectTransform.sizeDelta.y + "before");
            _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, totalHeight);
            Debug.Log(_rectTransform.sizeDelta.y + "after");
        }
    }
}
