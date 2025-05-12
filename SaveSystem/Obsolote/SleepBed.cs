using Managers;
using Managers.Interfaces;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.Serialization;
/// <summary>
/// Event that is called when the player switches the sleep menu
/// </summary>
public delegate void SleepMenuSwitch();
/// <summary>
/// Handles the bed interaction [Obsolete]
/// </summary>
public class SleepBed : MonoBehaviour, IInteractable 
{
    /// <summary>
    /// Event that is called when the player chooses a file
    /// </summary>
    public event SleepMenuSwitch SleepMenuSwitch;
    
    [FormerlySerializedAs("SleepMenuObject")] [SerializeField] private GameObject sleepMenuObject;
    [FormerlySerializedAs("IsMotherShip")] [SerializeField] private bool isMothership;
    private bool _isSleepMenuActive;
    private DevSaveData DevSaveData;

    /// <summary>
    ///  Sets the sleep menu object to active and invokes the SleepMenuSwitch event depending on the current saving options
    /// </summary>
    public void Interact()
    {
        Debug.Log("attempt sleep");
       
#if !UNITY_EDITOR

     

             if (SaveData.Instance.currentSavingOptions != SaveData.SavingOptions.None)
             {
                   if (SaveData.Instance.currentSavingOptions != SaveData.SavingOptions.MotherShipOnly)
                   {
                     SleepMenuSwitch?.Invoke();
                   }
                 else
                    {
                         if (isMothership)
                         {
                             SleepMenuSwitch?.Invoke();
                         }
                         SleepMenuSwitch?.Invoke();
            
                    }
             
                if (isMothership)
                {
                    SleepMenuSwitch?.Invoke();
                }
            
            }
        

    
#endif
#if UNITY_EDITOR
     
        
            Debug.Log("didnt stopped this" +GameManager.Instance. inSettings);
                   
            if (SaveData.Instance != null)
            {
                if (SaveData.Instance.currentSavingOptions != SaveData.SavingOptions.None)
                {
                    if (SaveData.Instance.currentSavingOptions != SaveData.SavingOptions.MotherShipOnly)
                    {
                        SleepMenuSwitch?.Invoke();
                    }
                    else
                    {
                        if (isMothership)
                        {
                            SleepMenuSwitch?.Invoke();
                        }
                    }
                }
            }
            else if ((SaveData.Instance == null))
            {
                DevSaveData = FindObjectOfType<DevSaveData>();
                if (DevSaveData != null)
                {
                    if (DevSaveData.currentSavingOptions != SaveData.SavingOptions.MotherShipOnly)
                    {
                        SleepMenuSwitch?.Invoke();
                        Debug.Log(
                            "You are set to a any place or anywhere save as you have not used the save system from the main menu");
                    }
                    else
                    {
                        if (isMothership)
                        {
                            SleepMenuSwitch?.Invoke();
                        }
                        else
                        {
                            SleepMenuSwitch?.Invoke();
                            Debug.Log(
                                "You are set to a standard save due to an error pls use the save system from the main menu to not get this error");
                        }
                    }
                }


            }
#endif
            else
            {
                SleepMenuSwitch?.Invoke();
                Debug.Log("Pls use the save system from the main menu instead");
            }

        
    }
}
