using System;
using System.Collections;
using System.Collections.Generic;
using Logss;
using Managers.SingletonManagers;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// Save component for progression
    /// </summary>
    public class ProgressionSaveComponent : BaseSaveComponent
    {
        /// <summary>
        /// Contains the save data
        /// </summary>
        [SerializeField]
        private ProgressionSaveData myData = new();
        
        /// <summary>
        /// Loads the save data from a string
        /// </summary>
        /// <param name="String">The string of save data</param>
        public override void LoadSaveDataFromString(string String) {
            Debug.Log("<color=red>Following data was loaded:</color>\"" + String);
            myData = JsonUtility.FromJson<ProgressionSaveData>(String);
            
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Loads the save data from the save data container
        /// </summary>
        [Button]
        public void LoadSaveData() 
        {
            StartCoroutine(WaitToLoad());
        }
        
        /// <summary>
        /// Yields a frame, then loads the data
        /// </summary>
        /// <returns></returns>
        private IEnumerator WaitToLoad()
        { 
            ProgressionManager.Instance.PreviousProgressionDataExists = myData.previousProgressionDataExists;
            yield return new WaitForEndOfFrame();
            
            //ProgressionManager.Instance.activeObjectivesCopy = myData.activeObjectives;
            ProgressionManager.Instance.completedObjectives = myData.completedObjectives;
            ProgressionManager.Instance.AccumulatedLogs = myData.accumulatedLogs;

            // List that stores all of the identifiers of the objectives from the active objs copy
            List<int> identifiers = new List<int>();
            List<int> miniIdentifiers = new List<int>();

            if (ProgressionManager.Instance.activeObjectives != null)
            {
                ProgressionManager.Instance.activeObjectivesCopy = new List<Objective>(myData.activeObjectives);
    
                // Add to our new list of identifiers
                foreach (var obj in ProgressionManager.Instance.activeObjectivesCopy)
                {
                    if (obj.miniObjectives.Count > 0)
                    {
                        identifiers.Add(obj.objectiveIdentifier);
                        
                        foreach (var miniObj in obj.miniObjectives)
                        {
                            if (miniObj.isComplete)
                            {
                                miniIdentifiers.Add(miniObj.miniObjectiveIdentifier);
                            }
                        }
                    }
                    else
                    {
                        identifiers.Add(obj.objectiveIdentifier);
                    }
                }
                
                // If we want to check the identifiers numbers for debugging
                //Debug.LogError(string.Join(", ", identifiers));
                //Debug.LogError(string.Join(", ", miniIdentifiers));
    
                // Check every obj in objective list, if one matches the identifier, activate it
                foreach (var obj in ProgressionManager.Instance.objectiveList)
                {
                    // Check if the identifier exists in the list
                    if (identifiers.Contains(obj.objectiveIdentifier)) 
                    {
                        if (obj.miniObjectives.Count > 0)
                        {
                            obj.ActivateObjective();
                            ProgressionManager.Instance.TrackActiveObjectives();
                            
                            foreach (var miniObj in obj.miniObjectives)
                            {
                                if (miniIdentifiers.Contains(miniObj.miniObjectiveIdentifier))
                                {
                                    //miniObj.isComplete = true;
                                    Debug.Log($"We are going to complete {miniObj.miniObjectiveName} based upon the identifier {miniObj.miniObjectiveIdentifier}");
                                    ProgressionManager.Instance.CompleteMiniObjective(miniObj.miniObjectiveIdentifier);
                                    //ProgressionManager.Instance.TrackActiveObjectives();
                                }
                            }
                        }
                        else
                        {
                            Debug.Log($"We are going to activate {obj.objectiveName} based upon the identifier {obj.objectiveIdentifier}");
                            obj.ActivateObjective();
                            ProgressionManager.Instance.TrackActiveObjectives();
                        }
                    }
                }
            }

            ProgressionManager.Instance.TrackActiveObjectives();
        }

        /// <summary>
        /// Saves the data about myself
        /// </summary>
        [Button]
        public override void SaveDataAboutMyself()
        {
            var hasChanged = false;
            foreach (var value in myData.GetType().GetFields())
            {
                if (value.GetValue(myData) != null)
                {
                    hasChanged = true;
                }
                
            }

            //Return if nothing has changed
            if (!hasChanged) 
            {
                return;
            }
            
            // APPLY
            myData.activeObjectives = ProgressionManager.Instance.activeObjectives;
            myData.completedObjectives = ProgressionManager.Instance.completedObjectives;
            myData.accumulatedLogs = ProgressionManager.Instance.AccumulatedLogs;
            myData.previousProgressionDataExists = true;

            //Add myself to the save manager
            SaveManager.Instance.AddSaveable(this);
            
            //Debug log
            Debug.Log("Saving " + ID);
        }

        /// <summary>
        /// The save data container
        /// </summary>
        [Serializable]
        private class ProgressionSaveData
        {
            /// <summary>
            /// List of active objectives
            /// </summary>
            public List<Objective> activeObjectives;
            
            /// <summary>
            /// List of completed objectives
            /// </summary>
            public List<Objective> completedObjectives;
            
            /// <summary>
            /// Flag for if the previous progression data exists
            /// </summary>
            public bool previousProgressionDataExists;
            
            /// <summary>
            /// List of accumulated logs
            /// </summary>
            public List<LOG> accumulatedLogs;
        }
        
        /// <summary>
        /// Returns the save data as a string
        /// </summary>
        /// <returns></returns>
        public override string GetSaveDataAsString()
        {
            SaveDataAboutMyself();
            Debug.Log("Returning data " + myData + " will be sent as " + JsonUtility.ToJson(myData));
            return JsonUtility.ToJson(myData);
        }
    }
}