using System.Collections;
using Managers;
using Managers.SingletonManagers;
using Menus;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Event that is called when the player chooses a file
/// </summary>
public delegate void ChosenFile();

/// <summary>
/// Event that is called when the player ends the menu pause
/// </summary>
public delegate void EndMenuPause();

/// <summary>
/// saves the game when the player clicks the save button [Obsolete]
/// </summary>
public class FileMenu : MonoBehaviour
{
   [SerializeField] private SleepMenu sleepMenu;
   [SerializeField] private GameObject SaveMenuObject;


   /// <summary>
   /// Event that is called when the player chooses a file
   /// </summary>
   public event ChosenFile OnFileChosen;
   
   /// <summary>
   /// Event that is called when the player ends the menu pause
   /// </summary>
   public event EndMenuPause OnEndMenuPause;
 
   /// <summary>
   /// Subscribes to the events on start
   /// </summary>
   private void Start()
   {
      //_sleepMenu = FindObjectOfType<SleepMenu>();
      sleepMenu.SaveFile += OpenSavingMenu;
      GameManager.Instance.AnywhereSaveClicked += OpenSavingMenu;

      SaveMenuObject.SetActive(false);
   }
   
   /// <summary>
   /// opens the saving menu
   /// </summary>
   private void OpenSavingMenu()
   {
      SaveMenuObject.SetActive(true);
      OnFileChosen?.Invoke();
      OnEndMenuPause?.Invoke();
      StartCoroutine(DelaySaveMenu());

   }

   /// <summary>
   /// closes the saving menu 
   /// </summary>
   /// <returns></returns>
   private IEnumerator DelaySaveMenu()
   {
      yield return new WaitForSecondsRealtime(1f);
      GameManager.Instance.inSleepMenu = false;
      SaveMenuObject.SetActive(false);
   }
}
