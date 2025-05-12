using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// The data for the MovePlayerHereSO [Obsolete]
    /// </summary>
    [CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/MovePlayerHereSOScriptableObject", order = 1)]
    public class MovePlayerHereSO : ScriptableObject
    {
        /// <summary>
        /// Is the player being moved from another scene?
        /// </summary>
        public bool fromAnotherScene = true;
    }
}