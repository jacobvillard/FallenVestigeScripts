using System.Linq;
using SaveSystem.NewSaveScripts;
using UnityEditor;
using UnityEngine;

namespace Editor
{
    /// <summary>
    /// Used to check for duplicate IDs on save components and regenerate them.
    /// </summary>
    public class RegenerateUniqueIDs
    {
        /// <summary>
        /// Checks for duplicate IDs and regenerates them.
        /// </summary>
        [MenuItem("Tools/Regenerate Unique IDs")]
        public static void CheckAndRegenerateIDs()
        {
            // Find all BaseSaveComponents in the scene
            var hits = GameObject.FindObjectsByType<BaseSaveComponent>(FindObjectsSortMode.None)
                .GroupBy(x => x.ID)
                .Where(group => group.Count() > 1);
        
            //Foreach component
            foreach (var hit in hits)
            {
                //For each basesavecomponent in the group
                foreach (var baseSaveComponent in hit)
                {
                    //If the baseSaveComponent ID is not the first one
                    Debug.Log("Hit! " + baseSaveComponent.gameObject.name, baseSaveComponent.gameObject);
                    
                    //If the baseSaveComponent is not the first one, reset the ID
                    baseSaveComponent.ResetIDs();
                }
            }
        }
    }
}