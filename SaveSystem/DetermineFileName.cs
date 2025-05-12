using Managers;
using Managers.SingletonManagers;
using UnityEngine;
using TMPro;


/// <summary>
/// Determines the file name of the save file
/// </summary>
public class DetermineFileName : MonoBehaviour
{
    [SerializeField] private TMP_Text fileText;
    [SerializeField] private string fileTextString;
    
    /// <summary>
    /// Reference to the main save menu
    /// </summary>
    public MainSaveMenu mainSaveMenu;
    
    /// <summary>
    /// On start, we get the file name from the text component
    /// </summary>
    private void Start()
    {
        if (fileText!= null)
        {
          fileTextString = fileText.text;
        }
    }
    
    /// <summary>
    /// Feeds the file name to the save data on button click
    /// </summary>
    public void ButtonSelected()
    { 

        Debug.Log(mainSaveMenu.deletionMode);
        if(mainSaveMenu.deletionMode)
        {
            mainSaveMenu.DeleteSave(fileTextString);
            return;
        }
        else
        {
            var mainSaveMenu = FindObjectOfType<MainSaveMenu>(true);
            mainSaveMenu.loadingCutscene.SetActive(true);
            mainSaveMenu.gameObject.SetActive(false);
            Debug.Log("The button of a save file has been pressed");
            GameManager.Instance.Play(fileTextString);
        }
    }
}
