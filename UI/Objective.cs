using System;
using System.Collections;
using System.Collections.Generic;
using Managers;
using Managers.SingletonManagers;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Holds all the content of the Objectives
/// </summary>
[System.Serializable]
public class Objective
{
    /// <summary>
    /// The status of the objective
    /// </summary>
    public enum ObjectiveStatus
    {
        Inactive,
        Active,
        Completed
    }

    /// <summary>
    /// The type of objective
    /// </summary>
    public enum ObjectiveType 
    {
        MainQuest,
        SideQuest,
    }
    
    /// <summary>
    /// The identifier for the objective
    /// </summary>
    [Header("<<Objective Data>>")]
    public int objectiveIdentifier;
    
    /// <summary>
    /// List of mini objectives related to the main objective
    /// </summary>
    public List<MiniObjective> miniObjectives = new();
    
    /// <summary>
    /// The objectives that the current one activates on completion
    /// </summary>
    public int[] objectivesToActivate;

    /// <summary>
    /// The image icon for the objective
    /// </summary>
    public Sprite imageIcon;
    
    // For the watch system to grab
    /// <summary>
    /// The name of the objective
    /// </summary>
    public string objectiveName = "Placeholder Name";
    
    /// <summary>
    /// The description of the objective
    /// </summary>
    [TextArea(3, 10)] public string objectiveDescription = "Be Descriptive!";
    
    /// <summary>
    /// The status of objective
    /// </summary>
    [FormerlySerializedAs("objectiveType")] public ObjectiveStatus objectiveStatus = ObjectiveStatus.Inactive;
    
    /// <summary>
    /// The type of the objective
    /// </summary>
    [FormerlySerializedAs("objectiveImportance")] public ObjectiveType objectiveType = ObjectiveType.MainQuest;
    
    /// <summary>
    /// The location of the objective for the marker
    /// </summary>
    public Vector3 objectiveLocation;
    
    /// <summary>
    /// The scene which the marker should only display in
    /// </summary>
    public int objectiveSceneToDisplay;
    
    /// <summary>
    /// The name of the voiceline to be played on objective activation
    /// </summary>
    [Space]
    [Header("Voiceline Data")]
    public string voicelineToPlay;
    
    /// <summary>
    /// Whether the voiceline should be delayed or not
    /// </summary>
    public bool isDelayingVoiceline;
    
    /// <summary>
    /// The amount of time to delay playing the voiceline
    /// </summary>
    public float timeToDelayVoiceline = 2f;
    
    // TODO: [RenameVariables]
    /// <summary>
    /// To update the UI whenever an objective starts / solution for game start and objectives that are activated
    /// through means other than the progression track
    /// </summary>
    public static Action objectiveActivated;

    /// <summary>
    /// Set the objective state to active
    /// </summary>
    public void ActivateObjective()
    {
        if (objectiveStatus == ObjectiveStatus.Inactive)
        {
            if (!string.IsNullOrEmpty(voicelineToPlay))
            {
                // All naming must match, the file name / AudioAssets asset sound name / Objective voicelineToPlay name
                
                // Stop any voiceline that might be playing
                foreach (var obj in ProgressionManager.Instance.completedObjectives)
                {
                    if (!string.IsNullOrEmpty(obj.voicelineToPlay))
                    {
                        AudioManager.Instance.StopPlay(obj.voicelineToPlay);
                    }
                }

                // Could possibly place this in an async instead of a coroutine
                if (isDelayingVoiceline)
                {
                    AudioManager.Instance.StartCoroutine(AudioManager.Instance.DelayVoiceline(timeToDelayVoiceline, voicelineToPlay, 1, null));
                }
                else
                {
                    AudioManager.Instance.PlaySoundByName(voicelineToPlay, 1, null);
                }

            }

            objectiveStatus = ObjectiveStatus.Active;
            
            if (miniObjectives.Count > 0)
            {
                foreach (var miniObjective in miniObjectives)
                {
                    //Debug.Log("We had a mini objective");
                    ProgressionManager.Instance.InstantiateMarker(miniObjective.miniObjectiveIdentifier);
                }
            }
            else
            {
                ProgressionManager.Instance.InstantiateMarker(objectiveIdentifier);
            }
            
            if (GameManager.Instance != null)
            {
                 GameManager.Instance.DisplayNotification(objectiveName  +" is now active.", objectiveDescription, imageIcon);//Plays the notification
                  Debug.Log(objectiveName + " is now active.");
            }
            else
            {
                // TODO: Move this
                AttemptActivation();
            }
        }   
        
        objectiveActivated?.Invoke();
    }

    
    /// <summary>
    /// Attempt to activate the objective
    /// </summary>
    /// <returns>Enumerator that waits for 1f before continuing</returns>
    private IEnumerator AttemptActivation()
    {
        while (GameManager.Instance == null)
        {
            yield return new WaitForSeconds(1); // Wait for 1 second before reattempting
        }

        GameManager.Instance.DisplayNotification(objectiveName + " is now active.", objectiveDescription, imageIcon);
        Debug.Log(objectiveName + " is now active.");
    }

    /// <summary>
    /// Set the objective state to completed
    /// </summary>
    public void CompleteObjective()
    {
        if (objectiveStatus == ObjectiveStatus.Active)
        {
            objectiveStatus = ObjectiveStatus.Completed;
            if(!GameManager.Instance) return;
            GameManager.Instance.DisplayNotification(objectiveName  +" is completed.", objectiveDescription, imageIcon);//Plays the notification
            Debug.Log(objectiveName + " is completed.");
        }
    }

    /// <summary>
    /// Class for mini objectives
    /// </summary>
    [System.Serializable]
    public class MiniObjective 
    {
        /// <summary>
        /// Purely an editor descriptor - Is never used
        /// </summary>
        public string miniObjectiveName = "Mini Obj Descriptor";
        
        /// <summary>
        /// The identifier of the mini objectives
        /// </summary>
        [Header("Mini Objective Data")]
        [Range(1000, 1500)] public int miniObjectiveIdentifier;
        
        /// <summary>
        /// Whether the mini objective is complete or not
        /// </summary>
        public bool isComplete;
        
        /// <summary>
        /// The location of the mini objective for the marker
        /// </summary>
        public Vector3 miniObjectiveLocation;
        
        /// <summary>
        /// The scene which the marker should only display in
        /// </summary>
        public int miniObjectiveSceneToDisplay;
    }
}
