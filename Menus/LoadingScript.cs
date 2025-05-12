using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Managers
{
    /// <summary>
    /// Manages the loading screen
    /// </summary>
    public class LoadingScript : MonoBehaviour
    {
    
        /// <summary>
        /// Reference to the loading text component
        /// </summary>
        [SerializeField] private TextMeshProUGUI text;
        
        /// <summary>
        /// The speed at which the loading text changes
        /// </summary>
        [SerializeField] private float LoadingTextSpeed = 0.2f;
    
        /// <summary>
        /// Reference to the tool tip text component
        /// </summary>
        [SerializeField] private TextMeshProUGUI toolTipText;
        
        /// <summary>
        /// A list of strings that the tool tip text can display
        /// </summary>
        [SerializeField] private List<string> strings = new ();
        
        /// <summary>
        /// The speed at which the tool tip text changes
        /// </summary>
        [SerializeField] private float toolTipSpeed = 2f;

        // A random int to select a random string from the list
        private int randomInt = -1;
    
        // Start is called before the first frame update
        void Start() 
        {
            //Get the text component if it is null
            if(text == null)text = GetComponent<TextMeshProUGUI>();
        }


        /// <summary>
        /// On enable, start the loading text coroutine and update the tool tip text
        /// </summary>
        private void OnEnable()
        {
            StartCoroutine(UpdateText());
            if(toolTipText == null)return;
            StartCoroutine(UpdateToolTipText());
        }

        /// <summary>
        /// On disable, stop the loading text coroutine and update the tool tip text
        /// </summary>
        private void OnDisable()
        {
            StopCoroutine(UpdateText());
            if(toolTipText == null)return;
            StopCoroutine(UpdateToolTipText());
        }

        /// <summary>
        /// Updates the loading text
        /// </summary>
        /// <returns></returns>
        private IEnumerator UpdateText()
        {
            while (true)
            {
                text.text = "Loading";
                yield return new WaitForSeconds(LoadingTextSpeed);
                text.text = "Loading.";
                yield return new WaitForSeconds(LoadingTextSpeed);
                text.text = "Loading..";
                yield return new WaitForSeconds(LoadingTextSpeed);
                text.text = "Loading...";
                yield return new WaitForSeconds(LoadingTextSpeed);
            }
        }
    
        /// <summary>
        /// Updates the tool tip text
        /// </summary>
        /// <returns></returns>
        private IEnumerator UpdateToolTipText()
        {
            while (true)
            {
                var lastInt = randomInt;
                while (randomInt == lastInt)
                {
                    randomInt = UnityEngine.Random.Range(0, strings.Count);
                }
                toolTipText.text = strings[randomInt];
                yield return new WaitForSeconds(toolTipSpeed);

            }
        }
    }
}
