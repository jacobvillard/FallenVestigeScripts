using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine.Serialization;

/// <summary>
/// Input character restrictions for the input field of save files
/// </summary>
public class InputCharacterRestrictions : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TMP_Text invalidText;

    /// <summary>
    /// Adds a listener to the input field on start
    /// </summary>
    private void Start()
    {
        inputField.onValueChanged.AddListener(ValidateInput);
    }
    
    /// <summary>
    /// checks if the input is valid and removes the last character if it is not
    /// </summary>
    /// <param name="input"></param>
    private void ValidateInput(string input)
    {
        string pattern = @"^[a-zA-Z0-9]*$";
        if (!Regex.IsMatch(input, pattern))
        {
            inputField.text = input.Substring(0, input.Length - 1);
            StartCoroutine(ShowNotValid());
        }

    }

    /// <summary>
    /// informs the user if the input is not valid
    /// </summary>
    /// <returns></returns>
    private IEnumerator  ShowNotValid()
    {
        invalidText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2);
        invalidText.gameObject.SetActive(false);
    }
}
