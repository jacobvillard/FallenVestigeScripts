using UnityEngine;

namespace SaveSystem.NewSaveScripts
{
    /// <summary>
    /// The data for the MovePlayerHereSO [Obsolete]
    /// </summary>
    [CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/MovePlayerHereMainSOScriptableObject", order = 1)]
    public class MovePlayerHereMainSO : ScriptableObject
    {
        /// <summary>
        /// The position to teleport the player to
        /// </summary>
        public Vector3 positionToTeleportTo;
        
        /// <summary>
        /// Is the player being teleported on scene load?
        /// </summary>
        public bool teleportThePlayerOnLoad = false;
    }
}