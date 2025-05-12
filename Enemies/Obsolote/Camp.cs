using Managers;
using UnityEngine;

//Namespace for the enemies
namespace Enemies {
    /// <summary>
    /// The camp class that handles the camp logic [Obsolete]
    /// </summary>
    public class Camp : MonoBehaviour {
    
        //Identifier for the camp, for the completion manager
        [SerializeField] private int campIdentifier;

        private void Start() {
            //Check if the camp has been completed
            if (CompletionManager.Instance.completedCamps.Contains(campIdentifier)) {
                //Destroy the camp if it has been completed
                Destroy(gameObject);
            }
      
        }
        /// <summary>
        /// Checks the camp status and destroys it if there are no more enemies left
        /// </summary>
        public void CheckCampStatus() {
        
            //Count the number of enemies in the camp
            var enemyCount = 0;
            
            //Loop through all the children of the camp
            foreach (Transform child in transform) {
                // Check if the child's layer matches the Enemy layer
                if (child.gameObject.layer == 7) {
                    enemyCount++;
                }
            
            }
        
            //If its one the enemy that called is the last one and is dead
            if (enemyCount == 1) {
                //Mark the camp as completed
                CompletionManager.Instance.completedCamps.Add(campIdentifier);
                
                //Destroy the camp
                Destroy(gameObject);
            }
       

        }
    }
}
