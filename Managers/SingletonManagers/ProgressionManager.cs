using System;
using System.Collections;
using System.Collections.Generic;
using Logss;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// TODO: Add support for multiple active main / side objectives at once

namespace Managers.SingletonManagers
{
    /// <summary>
    /// Handles the progression within the game
    /// </summary>
    public class ProgressionManager : Singleton<ProgressionManager>
    {
        /// <summary>
        /// List of all the objectives in the game
        /// </summary>
        public List<Objective> objectiveList;
        
        /// <summary>
        /// List of all the active objectives in the game
        /// </summary>
        public List<Objective> activeObjectives;
        
        /// <summary>
        ///  List of all the active objectives in the game
        /// </summary>
        public List<Objective> activeObjectivesCopy;

        /// <summary>
        /// List of all the completed objectives in the game
        /// </summary>
        public List<Objective> completedObjectives;
        
        private bool previousProgressionDataExists;

        // For the save system
        private const int ObjectiveToActivate = 0;

        /// <summary>
        /// Flag for previous progression data existing
        /// </summary>
        public bool PreviousProgressionDataExists
        {
            get => previousProgressionDataExists;
            set => previousProgressionDataExists = value;
        }

        /// <summary>
        /// Check if there are objectives within a range and mark the specified objective as active.
        /// </summary>
        private void Start()
        {
            StartCoroutine(FirstTimeLoadInitialise());
        }

        /// <summary>
        /// Allows time for save data to load if it exists, if it doesn't loads the first objective
        /// </summary>
        /// <returns></returns>
        private IEnumerator FirstTimeLoadInitialise()
        {
            yield return new WaitForSeconds(1f);
            if (!previousProgressionDataExists)
            {
                if (objectiveList.Count > 0 && ObjectiveToActivate < objectiveList.Count)
                {
                    objectiveList[ObjectiveToActivate].ActivateObjective();
                }
                TrackActiveObjectives();
                previousProgressionDataExists = true;
            }

            foreach (var log in accumulatedLogs)
            {
                InstantiateLog(log);
            }
        }

        /// <summary>
        /// Ability to autocomplete objectives for testing
        /// </summary>
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.K))
            {
                foreach (var objective in new List<Objective>(activeObjectives))
                {
                    if (objective.miniObjectives.Count > 0)
                    {
                        foreach (var miniObjective in objective.miniObjectives)
                        {
                            CompleteMiniObjective(miniObjective.miniObjectiveIdentifier);
                        }
                    }
                    else if (objective.miniObjectives.Count == 0)
                    {
                        ObjectiveCompleted(objective);
                    }
                }
            }
        }
    
    
        /// <summary>
        /// Handles the completion of a mini objective - sub parts of a main objective
        /// </summary>
        /// <param name="miniObjectiveIdentifier"></param>
        public void CompleteMiniObjective(int miniObjectiveIdentifier)
        {
            // Validation
            if (activeObjectives.Count <= 0)
            {
                // Trace down what is calling this when it shouldn't be (OnDestroy in OnDestroyObjectiveComplete.cs)
                // Debug.Log($"Called from: {new System.Diagnostics.StackTrace()}"); 
                Debug.Log("No active objectives to complete mini objective for");
                return;
            }


            // Find the mini objective and mark it as complete
            foreach (var i in activeObjectives[0].miniObjectives)
            {
                if (i.miniObjectiveIdentifier == miniObjectiveIdentifier)
                {
                    //Debug.LogError("Event shouldve fired");
                    OnObjectiveCompletion?.Invoke(i.miniObjectiveIdentifier);
                    i.isComplete = true;
                    break;
                }
            }
        
            var allComplete = true;
        
            // If any mini objective is not complete, set allComplete to false
            foreach (var i in activeObjectives[0].miniObjectives)
            {
                if (!i.isComplete)
                {
                    allComplete = false;
                    break;
                }
            }

            // If all mini objectives are complete call the marker for all mini objectives complete
            if (allComplete)
            {
                Debug.Log("All mini objectives are complete for " + activeObjectives[0] + "!");
                OnAllMiniObjectivesComplete();
            }
        }

        /// <summary>
        /// Called when all mini objectives are complete - own method in case of further development
        /// </summary>
        private void OnAllMiniObjectivesComplete()
        {
            // Needs changing incase we have multiple objectives active that have mini objectives
            ObjectiveCompleted(activeObjectives[0]);
        }

        /// <summary>
        /// Mark an objective as completed
        /// </summary>
        /// <param name="objective">The objective we are marking as completed</param>
        public void ObjectiveCompleted(Objective objective)
        {
            objective.CompleteObjective();
            completedObjectives.Add(objective);
            // Call the OnObjectiveCompletion event so that the objective waypoint can be removed
            OnObjectiveCompletion?.Invoke(objective.objectiveIdentifier);
        
            // Remove the active objective from the active objective list
            if (activeObjectives.Contains(objective))
            {
                activeObjectives.Remove(objective);
            }
        
            // Check the identifiers to activate against the identifiers in the objective list
            foreach (var objectiveToActivate in objective.objectivesToActivate)
            {
                foreach (var inactiveObjectives in objectiveList)
                {
                    // Check the identifier matches and ensure that the objective is not already active or completed
                    if (inactiveObjectives.objectiveIdentifier == objectiveToActivate && inactiveObjectives.objectiveStatus == Objective.ObjectiveStatus.Inactive)
                    {
                        inactiveObjectives.ActivateObjective();
                    }
                }
            }
        
            TrackActiveObjectives();
        
            // Check if all the objectives are complete
            CheckObjectiveProgression();
        }

        /// <summary>
        /// Begin an objective - mark it as active
        /// </summary>
        /// <param name="objectiveToActivate"></param>
        public void BeginObjective(int objectiveToActivate)
        {
            {
                foreach (var inactiveObjectives in objectiveList)
                {
                    // Check the identifier matches and ensure that the objective is not already active or completed
                    if (inactiveObjectives.objectiveIdentifier == objectiveToActivate && inactiveObjectives.objectiveStatus == Objective.ObjectiveStatus.Inactive)
                    {
                        inactiveObjectives.ActivateObjective();
                    }
                }
            }
        
            TrackActiveObjectives();
        
            // Check if all the objectives are complete
            CheckObjectiveProgression();
        }
        
        /// <summary>
        /// Event that is called when an objective is completed
        /// </summary>
        public static event Action<int> OnObjectiveCompletion;
        
        /// <summary>
        /// Objective marker prefab and parent
        /// </summary>
        [SerializeField] private GameObject objectiveMarkerPrefab;
        [SerializeField] private Transform objectiveMarkerParent;
        /// <summary>
        /// Handles the instantiation of the objective marker
        /// </summary>
        /// <param name="objectiveToActivate">The objective identifier</param>
        public void InstantiateMarker(int objectiveToActivate)
        {
            StartCoroutine(Delay(objectiveToActivate));
        }

        /// <summary>
        /// Delays the instantiation of the objective marker by 1 second
        /// </summary>
        /// <param name="objectiveToActivate"></param>
        /// <returns></returns>
        private IEnumerator Delay(int objectiveToActivate)
        {
            yield return new WaitForSeconds(1f);
            var marker = Instantiate(objectiveMarkerPrefab);
            var markerHandler = marker.GetComponent<ObjectiveMarker>();
            //markerHandler.Subscription();

            // Cannot call directly have to do it in a coroutine otherwise field is not filled
            StartCoroutine(GrabTargetLocation(objectiveToActivate, markerHandler, marker));
        }

        /// <summary>
        /// Iterates through the objectives and grabs the target location for the objective marker and sets it.
        /// </summary>
        /// <param name="objectiveToActivate">The objective identifier</param>
        /// <param name="markerHandler">The script on the marker GameObject</param>
        /// <param name="marker">The marker GameObject</param>
        /// <returns></returns>
        private IEnumerator GrabTargetLocation(int objectiveToActivate, ObjectiveMarker markerHandler, GameObject marker)
        {
            // Debug.Log("Called GrabTargetLocation");
            // While the objective target is null, keep checking for the target
            while (markerHandler.objectiveTarget == Vector3.zero)
            {
                foreach (var objective in activeObjectives)
                {
                    if (objective.miniObjectives.Count == 0 && objective.objectiveIdentifier == objectiveToActivate)
                    {
                        // Set the objective values to the marker handler
                        markerHandler.SetObjectiveTarget(objective.objectiveLocation);
                        markerHandler.objectiveIdentifier = objectiveToActivate;
                        markerHandler.ObjectiveSceneToDisplay = objective.objectiveSceneToDisplay;
                        marker.transform.SetParent(objectiveMarkerParent);
                    }
                    else if (objective.miniObjectives.Count > 0)
                    {
                        foreach (var miniObjective in objective.miniObjectives)
                        {
                            if (miniObjective.miniObjectiveIdentifier == objectiveToActivate)
                            {
                                // Set the mini objective values to the marker handler
                                Debug.Log("Set a mini objective value. " +
                                          $"Name: {miniObjective.miniObjectiveName} " +
                                          $"Identifier: {miniObjective.miniObjectiveIdentifier} " +
                                          $"Target: {miniObjective.miniObjectiveLocation}");
                                markerHandler.SetObjectiveTarget(miniObjective.miniObjectiveLocation);
                                markerHandler.objectiveIdentifier = miniObjective.miniObjectiveIdentifier;
                                markerHandler.ObjectiveSceneToDisplay = miniObjective.miniObjectiveSceneToDisplay;
                                marker.transform.SetParent(objectiveMarkerParent);
                            }
                        }
                    }
                }
            
                // Wait a second before trying again
                yield return new WaitForSeconds(1);
            }
        }

        /// <summary>
        /// When all the objectives are completed - do something
        /// </summary>
        private void CheckObjectiveProgression()
        {
            if (AllObjectivesCompleted())
            {
                // Something cool
                Debug.Log("All of the objectives were completed!");
            }
        }

        /// <summary>
        /// Checks if all the objectives are completed
        /// </summary>
        /// <returns>True if all objectives are completed</returns>
        private bool AllObjectivesCompleted()
        {
            return objectiveList.TrueForAll(objective => objective.objectiveStatus == Objective.ObjectiveStatus.Completed);
        }

        /// <summary>
        /// Clear the active objectives list and add the current active objective to the list
        /// </summary>
        public void TrackActiveObjectives()
        {
            // Clear any existing entries to avoid duplicates
            activeObjectives.Clear(); 

            foreach (var objective in objectiveList)
            {
                if (objective.objectiveStatus == Objective.ObjectiveStatus.Active)
                {
                    activeObjectives.Add(objective);
                }
            }
        }

        #region Progression System UI Integration
    
        // Needed for the instantiation of the objective icons
        [Header("Objective Icon Stuff")]
        [SerializeField] private GameObject objectiveIconPrefab;
        [SerializeField] private Transform objectiveShortlistParent;
    
        [SerializeField] private List<GameObject> instantiatedObjectiveIcons = new ();

        /// <summary>
        /// Update the objectives on the scrollbar on the left of the watch UI
        /// </summary>
        public void UpdateObjectiveShortlist()
        {
            // Could replace this with something that does not destroy all the time
            // All the time being when the fullscreen watch is opened
        
        
            foreach (var icon in instantiatedObjectiveIcons)
            {
                Destroy(icon);
            }
            instantiatedObjectiveIcons.Clear();
        
            foreach (var objective in activeObjectives)
            {
                InstantiateObjectiveIcon(objective);
            }

            // Reverse the list so the most recently completed objectives appear first
            var tempObjectiveList = completedObjectives;
            tempObjectiveList.Reverse();
        
            // Display completed objectives below the active objectives
            foreach (var objective in tempObjectiveList)
            {
                InstantiateObjectiveIcon(objective);
            }
        
       
        }

        /// <summary>
        /// Instantiate an objective icon for the objective shortlist and set the data
        /// </summary>
        /// <param name="objective">The objective</param>
        private void InstantiateObjectiveIcon(Objective objective)
        {
            var objectiveIcon = Instantiate(objectiveIconPrefab, objectiveShortlistParent);

            // Get the TMP_Text components from the instantiated prefab
            var textComponents = objectiveIcon.GetComponentsInChildren<TMP_Text>();
            var spriteComponents = objectiveIcon.GetComponentsInChildren<Image>();

            if (textComponents.Length >= 2)
            {
                textComponents[0].text = objective.objectiveName;
                textComponents[1].text = objective.objectiveDescription;
            }
        
            if (spriteComponents.Length > 0)
            {
                // Grab the second sprite component for the icon which will be the Objective
                spriteComponents[1].sprite = objective.imageIcon;
            }

            // Grey out the box for completed objectives
            if (objective.objectiveStatus == Objective.ObjectiveStatus.Completed)
            {
                objectiveIcon.GetComponent<Image>().color = Color.green;
            }

            // Add the instantiated icon to the list for tracking
            instantiatedObjectiveIcons.Add(objectiveIcon);
        }
    
        #endregion
    
        #region Log Progression System UI Integration
    
        // Needed for the instantiation of the objective icons
        [Header("Log Icon Stuff")]
        [SerializeField] private GameObject logPrefab;
        [SerializeField] private Transform logShortlistParent;

        [SerializeField] private List<LOG> accumulatedLogs;
        
        /// <summary>
        /// List of accumulated the logs in the game
        /// </summary>
        public List<LOG> AccumulatedLogs
        {
            get => accumulatedLogs;
            set => accumulatedLogs = value;
        }

        /// <summary>
        /// Record a log in the game
        /// </summary>
        /// <param name="log">The note itself</param>
        public void RecordLog(LOG log)
        {
            accumulatedLogs.Add(log);
            InstantiateLog(log);
        }
        
        /// <summary>
        /// Instantiate a log for the log shortlist
        /// </summary>
        /// <param name="log">The note itself</param>
        private void InstantiateLog(LOG log)
        {
            var logObject = Instantiate(logPrefab, logShortlistParent);

            // Place the new child at the top of the list in the hierarchy
            logObject.transform.SetSiblingIndex(0);
        
            // Get the TMP_Text components from the instantiated prefab
            var textComponents = logObject.GetComponentsInChildren<TMP_Text>();
            var spriteComponents = logObject.GetComponentsInChildren<Image>();

            if (textComponents.Length >= 2)
            {
                textComponents[0].text = log.name;
                textComponents[1].text = log.logDescription;
            }
        
            if (spriteComponents.Length > 0)
            {
                spriteComponents[1].sprite = log.sprite;
            }
        }
    
        #endregion
    }
}
