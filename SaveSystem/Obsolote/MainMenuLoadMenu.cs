using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Event that is called when the player chooses a file
/// </summary>
public delegate void PassFileDataHandler(string FileName);

//todo manage saves in this script, creation deletion, prefabing and displaying info including img, difficulty, save name, save time and play time
/// <summary>
/// the old save main menu [Obsolete]
/// </summary>
public class MainMenuLoadMenu : MonoBehaviour
{
    [SerializeField] private GameObject LoadMenuObject;
    
    /// <summary>
    /// File name string
    /// </summary>
    public string FileName;
    
    /// <summary>
    /// Event that is called when the player chooses a file
    /// </summary>
    public event PassFileDataHandler passFileData;
    
    /// <summary>
    /// Turns off the load menu on start
    /// </summary>
    void Start()
    {
         LoadMenuObject = gameObject;
         LoadMenuObject.SetActive(false);
    }

    // todo consolodate into function for as many saves with cap
    /// <summary>
    /// sets file name to First_Save_Slot
    /// </summary>
    public void File1()
    {
        FileName ="First_Save_Slot";
        LoadMenuObject.SetActive(false);
        passFileData?.Invoke(FileName);
        Debug.Log(FileName + " passed");
    }
    
    /// <summary>
    /// sets file name to Second_Save_Slot
    /// </summary>
    public void File2()
    {
        FileName = "Second_Save_Slot";
        LoadMenuObject.SetActive(false);
        passFileData?.Invoke(FileName);
    }
    /// <summary>
    /// closes the load menu
    /// </summary>
    public void CloseLoadMenu()
    {
        LoadMenuObject.SetActive(false);
    }
    
}
