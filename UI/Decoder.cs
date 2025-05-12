using System.Collections;
using System.Collections.Generic;
using Managers.SingletonManagers;
using UnityEngine;
using TMPro;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Handles the safe unlocking system
/// </summary>
public class Decoder : Singleton<Decoder>
{
    [SerializeField] private List<GameObject>  lootedSafeObj;
    
    /// <summary>
    /// The current safe object
    /// </summary>
    public GameObject currentSafeObj;
    [SerializeField] private TMP_InputField inputField;

    [SerializeField] private string code = "111111";
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button returnButton;

    /// <summary>
    /// The answer text TMP
    /// </summary>
    public TMP_Text answerText; 
    [FormerlySerializedAs("Startingcolour")] [SerializeField] private Color startingColour = Color.black;
    [FormerlySerializedAs("AnswerColour")] [SerializeField] private Color answerColour;

    [SerializeField] private Color correctColour = Color.cyan; 
    [SerializeField] private Color wrongColour = Color.red;
    
    /// <summary>
    /// The change duration for the animation
    /// </summary>
    public float changeDuration = 0.5f;
    
    /// <summary>
    /// The amount of times the answer text will change colour
    /// </summary>
    public int numberOfChanges = 5;
    private bool _isChanging = false;
    private bool _answeredCorrectly;
   
    /// <summary>
    /// The default position of the answer text
    /// </summary>
    public Vector3 defaultPosition = new Vector3( 0,0,0);
    
    /// <summary>
    /// The left position of the answer text
    /// </summary>
    public Vector3 leftPosition= new Vector3( -10,0,0);
    
    /// <summary>
    /// The right position of the answer text
    /// </summary>
    public Vector3 rightPosition = new Vector3( 10,0,0);

    /// <summary>
    /// Updates the required code to open the safe for the corresponding safw
    /// </summary>
    /// <param name="newCode">The code to be used</param>
    public void NewCode(string newCode)
    {
        code = newCode;
    }
    
    /// <summary>
    /// When pressing the confirm button checks if the code is correct
    /// </summary>
    public void OnConfirm()
    { 
        confirmButton.interactable = false;
        returnButton.interactable = false;
        if (inputField.text == code)
        {
            _answeredCorrectly = true;
            //Debug.LogError("Correct");
            answerColour = correctColour;
            if (!_isChanging)
            {
                StartCoroutine(AnswerAnimation());
            }
            
            GameManager.Instance.SetCursorState(CursorLockMode.Locked, false);
           
            StartCoroutine(OnAnswerDelay());
            inputField.interactable = false;
        }
        else
        {
            answerColour = wrongColour;
          
            if (!_isChanging)
            {
                StartCoroutine(AnswerAnimation());
            }
            StartCoroutine(OnAnswerDelay());
            Debug.LogError("inCorrect");
            inputField.interactable = false;
        }
    }

    /// <summary>
    /// Plays an animation when the answer is correct or wrong, both have a change colour animation whilst wrong has a shake animation
    /// </summary>
    /// <returns>Enumerator that waits for the end of a frame before continuing</returns>
    private IEnumerator AnswerAnimation()
    {
        for (var i = 0; i < numberOfChanges; i++)
        {
            var elapsedTime = 0f;
            var startColour = (i % 2 == 0) ? startingColour : answerColour;
            var targetColour = (i % 2 == 0) ? answerColour : startingColour;
           
            if (!_answeredCorrectly)
            {
                var startPos = (i % 2 == 0) ? leftPosition : rightPosition;
                var targetPos = (i % 2 == 0) ? rightPosition : leftPosition;

                while (elapsedTime < changeDuration)
                {
                    answerText.rectTransform.localPosition = Vector3.Lerp(startPos, targetPos, elapsedTime / changeDuration);
                   
                    answerText.color = Color.Lerp(startColour, targetColour, elapsedTime / changeDuration);
                    elapsedTime += Time.unscaledDeltaTime;
                    yield return null;
                }

                answerText.rectTransform.localPosition = targetPos;
            }
            else
            {
                while (elapsedTime < changeDuration)
                {
                    answerText.color = Color.Lerp(startColour, targetColour, elapsedTime / changeDuration);
                    elapsedTime += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
            answerText.color = targetColour;
            yield return new WaitForSecondsRealtime(0.1f);
        }

        answerText.color = startingColour;
        yield return new WaitForSecondsRealtime(0.1f);
        _isChanging = false;
    }
    
    /// <summary>
    /// Closes the decoder and resets the input field
    /// </summary>
    public void OnReturn()
    {
        Time.timeScale = 1f;
        GameManager.Instance.SetCursorState(CursorLockMode.Locked, false);
        GameManager.Instance.inDecoderUI = false;
        inputField.text = "";
        currentSafeObj = null;
        gameObject.SetActive(false);
        answerText.color = startingColour;
    }

    /// <summary>
    /// Sets it back to the values it should depending on if its right or wrong.
    /// </summary>
    /// <returns>Enumerator that waits for 3.1f realtime before continuing</returns>
    private IEnumerator OnAnswerDelay()
    { 
        //Debug.LogError("Ihave enntred here");
        yield return new WaitForSecondsRealtime(3.1f);
        //Debug.LogError("I have killed here");
        
        answerText.color = startingColour;
        answerText.rectTransform.localPosition = new Vector3(0, 0, 0);
        inputField.text = "";
        if (_answeredCorrectly)
        { 
            // Unpause the game
            Time.timeScale = 1f;
            GameManager.Instance.SetCursorState(CursorLockMode.Locked, false);
            if (currentSafeObj != null && currentSafeObj.GetComponent<CodeSwitch>() != null)
            {
                var codeSwitch = currentSafeObj.GetComponent<CodeSwitch>();
                lootedSafeObj.Add(currentSafeObj); 
                codeSwitch.Disable();
            }
            
            // Reset flags
            GameManager.Instance.inDecoderUI = false;
            gameObject.SetActive(false);
            _answeredCorrectly= false;
            inputField.interactable = true;
            confirmButton.interactable = true;
            returnButton.interactable = true;
        }

        // Reset flags
        confirmButton.interactable = true;
        returnButton.interactable = true;
        inputField.interactable = true;
    }
}
