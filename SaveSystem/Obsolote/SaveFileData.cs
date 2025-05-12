using UnityEngine;
using System; // For DateTime

/// <summary>
/// Scriptable object that holds the data for a save file [Obsolete]
/// </summary>
[CreateAssetMenu(fileName = "NewSaveFileData", menuName = "SaveFileData")]
public class SaveFileData : ScriptableObject
{
    /// <summary>
    /// Prefab for the save file
    /// </summary>
    public GameObject saveFileObject;
    
    /// <summary>
    /// File name string
    /// </summary>
    public string fileName;
    
    [SerializeField] private string lastModifiedTimeString; 

    /// <summary>
    /// Date and time of the last modification
    /// </summary>
    public DateTime LastModifiedTime
    {
        get => DateTime.Parse(lastModifiedTimeString);
        set => lastModifiedTimeString = value.ToString("o");
    }
}
