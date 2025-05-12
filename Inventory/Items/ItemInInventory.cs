using System.Collections;
using System.Linq;
using Managers;
using UnityEngine;
using UnityEngine.Serialization;

// namespace Inventory
namespace Inventory
{
    /// <summary>
    /// Determines if an item is in the inventory for the objective to be completed
    /// </summary>
    public class ItemInInventory : ObjectiveTriggerBase
    { 
        [SerializeField] private int mainObjectiveIdentifier ; // The main objective identifier
        [SerializeField] private int miniObjectiveIdentifier;  // The mini objective identifier
        [FormerlySerializedAs("ItemIdentifier")] [SerializeField] private int itemIdentifier; // The item identifier
    
        /// <summary>
        /// Start is called before the first frame update
        /// </summary>
        private void Start()
        {
            // Start the coroutine to check and destroy the item
            StartCoroutine(DelayedCheckAndDestroy());
        }

 
        /// <summary>
        /// Runs a delayed check and destroy
        /// </summary>
        /// <returns></returns>
        private IEnumerator DelayedCheckAndDestroy()
        {
            // Wait for the end of the frame to check and destroy
            yield return new WaitForEndOfFrame();

            // Check and destroy the item
            CheckAndDestroy();
            FixedCheckAndDestroy();
        }

        /// <summary>
        /// Checks if is completed and destroys the object if it is
        /// </summary>
        private void CheckAndDestroy()
        {  
          /*  Debug.Log("Check and destroy runs");
            var isCompleted = ProgressionManager.Instance.completedObjectives.Any
                (o => o.objectiveIdentifier == mainObjectiveIdentifier);
            if (!isCompleted)
            {
                isCompleted = ProgressionManager.Instance.completedObjectives.Any
                (o => o.miniObjectives.Any
                    (m => m.miniObjectiveIdentifier == miniObjectiveIdentifier && m.isComplete));
            }
            else if (isCompleted)
            {
                Destroy(gameObject); 
            }*/
        
           // Debug.Log("Checks" + miniObjectiveIdentifier);
            //Debug.Log("Checks" + isCompleted);
        }

        /// <summary>
        /// Completion manager check and destroys the object if it completed
        /// </summary>
        private void FixedCheckAndDestroy()
        {
            if (CompletionManager.Instance.OneTimeWeapons.Contains(itemIdentifier))
            {
              Destroy(gameObject);
               // gameObject.SetActive(false);
            }
        }
    }
}
