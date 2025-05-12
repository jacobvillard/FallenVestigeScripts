using UnityEngine;
using TMPro;
/// <summary>
/// manages difficulty settings [Obsolote]
/// </summary>
public class DifficultyMenu : MonoBehaviour
{ 

    //Dropdown variables
    [SerializeField] private TMP_Dropdown difficultyOptionsDropdown;
    [SerializeField] private TMP_Dropdown savingOptionsDropdown;
    [SerializeField] private TMP_Dropdown healthRecoveryRateDropDropdown;
    [SerializeField] private TMP_Dropdown enemyStrengthDropdown;
    [SerializeField] private TMP_Dropdown itemSpawnRateDropdown;
    
    /// <summary>
    /// Sets the default values of the dropdowns on start
    /// </summary>
    private void Start()
    {
        SetDifficultSettings();
    }
    
    /// <summary>
    /// sets the values depending on the selected difficulty
    /// </summary>
    private void SetDifficultSettings()
    { 
        var dropdownText = difficultyOptionsDropdown.options[difficultyOptionsDropdown.value].text;

        Debug.Log("Button text: " + dropdownText);

        // Set HealthRecovery based on selected difficulty
        switch (dropdownText)
        { 
            case "Easy":
                healthRecoveryRateDropDropdown.value = 0;
                enemyStrengthDropdown.value = 0;
                itemSpawnRateDropdown.value = 0;
                savingOptionsDropdown.value = 0;
                break;
            case "Normal":
                healthRecoveryRateDropDropdown.value = 1;
                enemyStrengthDropdown.value = 1;
                itemSpawnRateDropdown.value = 1;
                savingOptionsDropdown.value = 1;
                break;
            case "Hard":
                healthRecoveryRateDropDropdown.value = 2;
                enemyStrengthDropdown.value = 2;
                itemSpawnRateDropdown.value = 2;
                savingOptionsDropdown.value = 2;
                break;
            case "Apocalyptic":
                healthRecoveryRateDropDropdown.value = 3;
                enemyStrengthDropdown.value = 3;
                itemSpawnRateDropdown.value = 3;
                savingOptionsDropdown.value = 3;
                break;
            case "Custom":
                break;
            default:
                Debug.LogWarning("Unexpected difficulty: " + dropdownText);
                break;
        }
        
        ToggleOtherDropdowns(dropdownText);
    }
    
    /// <summary>
    /// toggles interactivity with other dropdowns
    /// </summary>
    /// <param name="selectedDifficulty">difficulty selected</param>
    private void ToggleOtherDropdowns(string selectedDifficulty)
    {
        var isInteractable = selectedDifficulty == "Custom"; 
        
        healthRecoveryRateDropDropdown.interactable = isInteractable; 
        enemyStrengthDropdown.interactable = isInteractable;
        itemSpawnRateDropdown.interactable = isInteractable;
        savingOptionsDropdown.interactable = isInteractable;
    }
    
    /// <summary>
    /// Sets the values of the selected difficulty
    /// </summary>
    public void CheckFinalSelection()
    {
        switch (difficultyOptionsDropdown.value)
        {
        case 0:
            SetDifficulty(SaveData.Difficulty.Easy, SaveData.HealthRecoveryRate.Fast, SaveData.EnemyStrength.Weak, SaveData.ItemSpawnRate.Abundant, SaveData.SavingOptions.Anywhere);
            break;
        case 1:
            SetDifficulty(SaveData.Difficulty.Normal, SaveData.HealthRecoveryRate.Slow, SaveData.EnemyStrength.Average, SaveData.ItemSpawnRate.Normal,SaveData.SavingOptions.SuitableLocations);
            break;
        case 2:
            SetDifficulty(SaveData.Difficulty.Hard, SaveData.HealthRecoveryRate.Slow, SaveData.EnemyStrength.Strong, SaveData.ItemSpawnRate.Scarce ,SaveData.SavingOptions.MotherShipOnly);
            break;
        case 3:
            SetDifficulty(SaveData.Difficulty.Apocalyptic, SaveData.HealthRecoveryRate.None, SaveData.EnemyStrength.Extraterrestrial, SaveData.ItemSpawnRate.None,SaveData.SavingOptions.None);
            break;
        case 4:
            SetCustomDifficulty();
            break;
        }
    }

    /// <summary>
    /// assigns the values to the selected difficulty
    /// </summary>
    /// <param name="difficulty">difficult</param>
    /// <param name="healthRate">health rate</param>
    /// <param name="enemyStrength">strength</param>
    /// <param name="spawnRate">spawn rate</param>
    /// <param name="savingOption">saving options</param>
    private void SetDifficulty(SaveData.Difficulty difficulty, SaveData.HealthRecoveryRate healthRate, SaveData.EnemyStrength enemyStrength, SaveData.ItemSpawnRate spawnRate, SaveData.SavingOptions savingOption )
    {
         SaveData.Instance.currentDifficulty = difficulty;
         SaveData.Instance.currentHealthRecoveryRate = healthRate;
         SaveData.Instance.currentEnemyStrength = enemyStrength;
         SaveData.Instance.currentItemSpawnRate = spawnRate;
         SaveData.Instance.currentSavingOptions = savingOption;
    }

    /// <summary>
    /// sets the values from the custom difficulty
    /// </summary>
    private void SetCustomDifficulty()
    { 
        SaveData.Instance.currentDifficulty = SaveData.Difficulty.Custom; 
        SaveData.Instance.currentHealthRecoveryRate = GetHealthRecoveryRateFromDropdown(healthRecoveryRateDropDropdown.value); 
        SaveData.Instance.currentEnemyStrength = GetEnemyStrengthFromDropdown(enemyStrengthDropdown.value); 
        SaveData.Instance.currentItemSpawnRate = GetItemSpawnRateFromDropdown(itemSpawnRateDropdown.value); 
        SaveData.Instance.currentSavingOptions = GetSavingOptionsFromDropdown(savingOptionsDropdown.value);
    }
    
    /// <summary>
    /// sets the saving options from the dropdown
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private SaveData.SavingOptions GetSavingOptionsFromDropdown(int value)
    {
        switch (value)
        { 
            case 0: 
                return SaveData.SavingOptions.Anywhere;
            case 1:
                return SaveData.SavingOptions.SuitableLocations;
            case 2: 
                return SaveData.SavingOptions.Anywhere;
            case 3:
                return SaveData.SavingOptions.MotherShipOnly;;
            default: 
                return SaveData.SavingOptions.Anywhere; 
        }
    }

    /// <summary>
    /// sets the health recovery rate from the dropdown
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private SaveData.HealthRecoveryRate GetHealthRecoveryRateFromDropdown(int value)
    { 
        switch (value)
        { 
            case 0: 
                return SaveData.HealthRecoveryRate.Fast; 
            case 1: 
                return SaveData.HealthRecoveryRate.Slow;
            case 2: 
                return SaveData.HealthRecoveryRate.None;
            default: 
                return SaveData.HealthRecoveryRate.Slow; 
        }
    }
    /// <summary>
    /// sets the enemy strength from the dropdown
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private SaveData.EnemyStrength GetEnemyStrengthFromDropdown(int value)
    { 
        switch (value)
        { 
            case 0: 
                return SaveData.EnemyStrength.Weak;
            case 1: 
                return SaveData.EnemyStrength.Average;
            case 2: 
                return SaveData.EnemyStrength.Strong;
            case 3: 
                return SaveData.EnemyStrength.Extraterrestrial;
            default: 
                return SaveData.EnemyStrength.Average; 
        }
    }

    /// <summary>
    /// sets the item spawn rate from the dropdown
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private SaveData.ItemSpawnRate GetItemSpawnRateFromDropdown(int value)
    { 
        switch (value) 
        { 
            case 0: 
                return SaveData.ItemSpawnRate.Abundant;
            case 1: 
                return SaveData.ItemSpawnRate.Normal;
            case 2: 
                return SaveData.ItemSpawnRate.Scarce;
            case 3: 
                return SaveData.ItemSpawnRate.None;
            default: 
                return SaveData.ItemSpawnRate.Normal; // Default to Normal if something goes wrong
        }
    }
}