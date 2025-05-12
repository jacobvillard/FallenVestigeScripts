using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages updating a slider value
/// </summary>
public class UpdateSlider : MonoBehaviour
{
    // TODO: [RenameVariables]
    [SerializeField] private Slider _slider;
    [SerializeField] private Slider _ParentSlider;

    /// <summary>
    /// Grab the slider components if needed
    /// </summary>
    private void Start()
    {
        if(_slider == null)
            _slider = GetComponent<Slider>();
        
        if(_ParentSlider == null)
            _ParentSlider = transform.parent.GetComponent<Slider>();
    }
    
    /// <summary>
    /// Update the slider value
    /// </summary>
    public void UpdateSliderValue()
    {
        if (_ParentSlider == null)
        {
            return;
        }
        
        _slider.value = _ParentSlider.value;
    }
}
