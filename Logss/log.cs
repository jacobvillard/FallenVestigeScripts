using UnityEngine;

//Namespace for logs
namespace Logss
{
    /// <summary>
    /// A class that represents a log
    /// </summary>
    [CreateAssetMenu(fileName = "Logs", menuName = "ScriptableObjects/logs", order = 1)]
    public class LOG : ScriptableObject
    {
        public string logName;                          //The name of the log
        [TextArea(15,30)]public string logDescription;  //The description of the log
        public bool isNote;                             //Is the log a note
        public Sprite sprite;                           //The sprite of the log
    }
}
