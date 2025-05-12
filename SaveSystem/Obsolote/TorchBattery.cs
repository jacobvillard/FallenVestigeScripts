using Environment;
using Inventory.Items;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Handles the battery charge of the torch
/// </summary>
public class TorchBattery : MonoBehaviour
{
    /// <summary>
    /// Battery charge value
    /// </summary>
    [Header("Battery Values")]
    public float batteryCharge = 100f;
    
    [SerializeField] private float maxBatteryCharge = 100f;  
    [SerializeField] private float minBatteryCharge = 0f;
    
    [SerializeField] private float chargeRate = 10f;
    [SerializeField] private float depletionRate = 10f;

    [Header("References")]
    [SerializeField] private Torch torch;
    
    private bool _isDayTime;
    
   /* private void OnEnable()
    {
        // Subscribe to the event using the delegate
        DayAndNightCycle.Instance.OnDayNightChange += HandleDayNightChange;
    }
    */

    /// <summary>
    /// On disable, unsubscribe from the event
    /// </summary>
    private void OnDisable()
    {
        // Unsubscribe when disabled
        DayAndNightCycle.Instance.OnDayNightChange -= HandleDayNightChange;
    }

    /// <summary>
    /// updates the bool value of isDayTime
    /// </summary>
    /// <param name="isDayTime"></param>
    private void HandleDayNightChange(bool isDayTime)
    {
        _isDayTime = isDayTime;
    }
    
    /// <summary>
    /// charges the battery for the torch during day time hours
    /// and depletes the battery when the torch is on
    /// </summary>
    private void Update()
    {
        
        _isDayTime = DayAndNightCycle.Instance.isDayTime;
        
        if (_isDayTime && batteryCharge < maxBatteryCharge && !(batteryCharge >= maxBatteryCharge))
        {
            ChargeBattery();
        }
        
        if (torch.torchLight.enabled && batteryCharge > minBatteryCharge)
        {
            DepleteBattery();
        }
    }

    /// <summary>
    /// increases battery charge over time
    /// </summary>
    private void ChargeBattery()
    {
        batteryCharge += Time.deltaTime * chargeRate;
        //Debug.Log("Battery is charging");
    }

    /// <summary>
    /// depletes battery charge over time
    /// </summary>
    private void DepleteBattery()
    {
        batteryCharge -= Time.deltaTime * depletionRate;
        //Debug.Log("Battery is depleting");
    }
}
