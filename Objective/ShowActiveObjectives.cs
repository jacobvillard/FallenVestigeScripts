using System.Text;
using Managers.SingletonManagers;
using TMPro;
using UnityEngine;

/// <summary>
/// Handles the display of active objectives on the UI
/// </summary>
public class ShowActiveObjectives : MonoBehaviour
{
    private TMP_Text _activeObjectivesText;
    private StringBuilder _stringBuilder;
    
    /// <summary>
    /// Subscribe to the relevant event, grab the TMP text component and call the text populate scheduler
    /// </summary>
    private void Start()
    {
        Objective.objectiveActivated += ForObjectiveActivation;
        ProgressionManager.OnObjectiveCompletion += SchedulePopulateObjectiveText;

        if (_activeObjectivesText == null)
        {
            _activeObjectivesText = GetComponentInChildren<TMP_Text>();
        }
        
        SchedulePopulateObjectiveText(0);
    }


    /// <summary>
    /// Unsuscribe from the relevant event
    /// </summary>
    private void OnDestroy()
    {
        Objective.objectiveActivated -= ForObjectiveActivation;
        ProgressionManager.OnObjectiveCompletion -= SchedulePopulateObjectiveText;
    }

    /// <summary>
    /// For objective activation, call the text populate scheduler
    /// </summary>
    private void ForObjectiveActivation()
    {
        SchedulePopulateObjectiveText(0);
    }
    
    /// <summary>
    /// Call the text populate scheduler
    /// </summary>
    private void OnEnable()
    {
        SchedulePopulateObjectiveText(0);
    }

    /// <summary>
    /// Calls the PopulateObjectiveText method at the end of the frame
    /// </summary>
    /// <param name="obsoleteIdentifier">Obsolete value, method takes in parameter as we reuse an event that sends an int</param>
    private void SchedulePopulateObjectiveText(int obsoleteIdentifier)
    {
        // Delay the call of PopulateObjectiveText to ensure the activeObjectives list is updated
        Invoke(nameof(PopulateObjectiveText), 0f);
    }
    
    /// <summary>
    /// Handles the population of the active objectives text
    /// </summary>
    private void PopulateObjectiveText()
    {
        if (!ProgressionManager.Instance || _activeObjectivesText == null)
        {
            return;
        }
        
        if (ProgressionManager.Instance.activeObjectives.Count == 0)
        {
            _activeObjectivesText.text = "No active objectives";
            return;
        }

        _stringBuilder = new StringBuilder();
        foreach (var objective in ProgressionManager.Instance.activeObjectives)
        {
            _stringBuilder.AppendLine(objective.objectiveName);
            _stringBuilder.AppendLine($"<size=20>{objective.objectiveDescription}</size>");
        }
        
        var activeObjectives = _stringBuilder.ToString();
        
        if (activeObjectives.Length > 0 && _activeObjectivesText != null)
        {
            _activeObjectivesText.text = activeObjectives;
            //Debug.Log(activeObjectives);
        }
        else
        {
            activeObjectives = "No active objectives";
            _activeObjectivesText.text = activeObjectives;
        }
        
    }
}
