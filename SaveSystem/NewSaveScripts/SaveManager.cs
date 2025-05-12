using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Managers.Interfaces;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SaveSystem.NewSaveScripts
{
    
    /// <summary>
    /// Manager for saving and loading data
    /// </summary>
    public class SaveManager : Singleton<SaveManager>
    {
        /// <summary>
        /// public event that is called when the game is saved
        /// </summary>
        public static event Action Save;
        
        /// <summary>
        /// List of saveables that are scene dependant
        /// </summary>
        private List<ISaveable> _saveables = new List<ISaveable>();
        
        /// <summary>
        /// List of saveables that are not scene dependant
        /// </summary>
        private List<ISaveable> _NotSceneDependentsaveables = new List<ISaveable>();
        
        /// <summary>
        /// Save data container for the current scene
        /// </summary>
        private SaveDictionaryContainer _saveDictionaryContainer = new SaveDictionaryContainer();
        
        /// <summary>
        /// Scene save data container
        /// </summary>
        private SceneSaves _sceneSaves = new SceneSaves();
        
        
        /// <summary>
        /// JSON data string that contains the save data
        /// </summary>
        [TextArea(15,20)]
        public string jsonData = "";

        /// <summary>
        /// Flag to check if this is the first time loading the scene
        /// </summary>
        public bool FirstTimeLoad = false;

        /// <summary>
        /// Calls the base awake method for singleton
        /// </summary>
        private new void Awake()
        {
            base.Awake();
        }
        
        /// <summary>
        /// Clears existing scene save data
        /// </summary>
        public void ClearSceneSaves() {
            _sceneSaves = new SceneSaves();
        }

        /// <summary>
        /// Adds a saveable to the list of saveables
        /// </summary>
        /// <param name="saveable">The saveable component</param>
        public void AddSaveable(ISaveable saveable)
        {
            if (!_saveables.Contains(saveable))
            {
                _saveables.Add(saveable);
            }
        }
        
        /// <summary>
        /// Adds a saveable to the list of saveables
        /// </summary>
        /// <param name="saveable">he saveable component</param>
        public void AddNotSceneDependantSaveable(ISaveable saveable)
        {
            if (!_NotSceneDependentsaveables.Contains(saveable))
            {
                _NotSceneDependentsaveables.Add(saveable);
            }
        }

        /// <summary>
        /// Overrides the build index for the current scene
        /// </summary>
        /// <param name="index"></param>
        public void OverrideBuildIndex(int index)
        {
            _sceneSaves.currentSceneIndex = index;
        }
        

        /// <summary>
        /// Saves the game
        /// </summary>
        [Button]
        public void SaveGame()
        {
            //Invoke the save event
            Save?.Invoke();
            
            //Get savedictionary container for the current scene
            var saveDictionaryContainer = new SaveDictionaryContainer();
            
            foreach (var saveable in _saveables) {
                if (saveable == null)
                {
                    Debug.Log("Some idiot deleted a savable before it was saved!");
                    continue;
                }
                var saveEntry = new SaveEntry {
                    ID = saveable.ID,
                    JsonValue = saveable.GetSaveDataAsString()
                };
                saveDictionaryContainer.Entries.Add(saveEntry);
            }
            
            // Save the current scene index and the save data to the scene saves
            if(_sceneSaves.sceneSaves == null) {
                _sceneSaves = new SceneSaves(); 
            }
            _sceneSaves.currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            _sceneSaves.sceneSaves[_sceneSaves.currentSceneIndex] = saveDictionaryContainer;
            
            
            //Save the non-scene dependant saveables
            saveDictionaryContainer = new ();
            foreach (var saveable in _NotSceneDependentsaveables) {
                if (saveable == null)
                {
                    Debug.Log("Some idiot deleted a savable before it was saved!");
                    continue;
                }
                var saveEntry = new SaveEntry {
                    ID = saveable.ID,
                    JsonValue = saveable.GetSaveDataAsString()
                };
                saveDictionaryContainer.Entries.Add(saveEntry);
            }
            
            //Save the current scene index and the save data to the scene saves at index 49
            _sceneSaves.sceneSaves[49] = saveDictionaryContainer;
            
            //Convert the scene saves to JSON
            jsonData = JsonUtility.ToJson(_sceneSaves);
            
            //Clear the saveables
            _saveables.Clear();
            _NotSceneDependentsaveables.Clear();
        }
        
        /// <summary>
        /// Flag to check if the scene is loading
        /// </summary>
        public bool loadingScene = false;
        
        /// <summary>
        /// Flag to check if the player position should be overridden
        /// </summary>
        public bool overridePlayerPosition = false;
        
        /// <summary>
        /// Vector3 position to spawn the player at
        /// </summary>
        public Vector3 playerPositionToSpawn;

        /// <summary>
        /// Loads the game
        /// </summary>
        [Button]
        public void LoadGame()
        {
            // Get the save data 
            _sceneSaves = JsonUtility.FromJson<SceneSaves>(jsonData);
            
            // Check if the current scene index is different from the saved scene index
            if (_sceneSaves.currentSceneIndex != SceneManager.GetActiveScene().buildIndex && !loadingScene) {
                Debug.Log($"Loading new index: {_sceneSaves.currentSceneIndex}");
                //Load the scene from index
                SceneManager.LoadScene(_sceneSaves.currentSceneIndex);
                
                //Start the coroutine to load the scene and wait for it to finish
                StartCoroutine(LoadSceneAndWait(_sceneSaves.currentSceneIndex));
            }
            else {
                //Load the current scene
                Debug.Log($"Loading this scene: {SceneManager.GetActiveScene().name}");
                StartCoroutine(WaitToLoad(SceneManager.GetActiveScene().buildIndex)); //Load the data from the current scene
                StartCoroutine(WaitToLoad(49)); //Load the data from index 49 
                loadingScene = false;
            }

        }
        
        /// <summary>
        /// Loads the scene asynchronously and waits until it's fully loaded
        /// </summary>
        private bool hasLoaded = false;

        /// <summary>
        /// Loads the scene and waits for it to finish loading
        /// </summary>
        /// <param name="sceneIndex">The scene index to load</param>
        /// <returns></returns>
        private IEnumerator LoadSceneAndWait(int sceneIndex)
        {
            if (hasLoaded) yield break;
            hasLoaded = true;

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIndex);
            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            StartCoroutine(WaitToLoad(sceneIndex));//Load the data from the current scene
            StartCoroutine(WaitToLoad(49)); //Load the data from index 49 
        }

        /// <summary>
        /// Applies the loaded data to the game objects
        /// </summary>
        /// <param name="sceneIndex">The scene index to load</param>
        /// <returns></returns>
        private IEnumerator WaitToLoad(int sceneIndex) {
            yield return new WaitForEndOfFrame();
            
            // Fetch all ILoadables in the current scene
            var loadables = FindObjectsOfType<MonoBehaviour>().OfType<ILoadable>().ToList();
            
            _saveDictionaryContainer = _sceneSaves.sceneSaves [sceneIndex]; 
            
            // Create a map of ID to JSON string
            var saveMap = new Dictionary<string, string>();
            foreach (var entry in _saveDictionaryContainer.Entries)
            {
                saveMap[entry.ID] = entry.JsonValue;
            }

            // Iterate over each ILoadable, then quickly grab the matching data by ID
            foreach (var loadable in loadables)
            {
                if (saveMap.TryGetValue(loadable.ID, out var jsonValue))
                {
                    Debug.Log(loadable.ID);
                    loadable.LoadSaveDataFromString(jsonValue);
                }
            }
        }
        


        /// <summary>
        /// Generates a unique ID
        /// </summary>
        /// <returns></returns>
        public static string GenerateUniqueID()
        {
            return System.Guid.NewGuid().ToString();
        }
    }
    
    /// <summary>
    /// This is the container for the entire save data (list of entries)
    /// </summary>
    [Serializable]
    public class SaveDictionaryContainer
    {
        /// <summary>
        /// List of save entries
        /// </summary>
        public List<SaveEntry> Entries = new List<SaveEntry>();
    }

    /// <summary>
    /// SceneSaves is a container for all the saves in the scene
    /// </summary>
    [Serializable]
    public class SceneSaves {
        /// <summary>
        /// The current scene index
        /// </summary>
        public int currentSceneIndex;
        
        /// <summary>
        /// The list of saveables for each scene
        /// </summary>
        public SaveDictionaryContainer[] sceneSaves = new SaveDictionaryContainer[50];
    }

    /// <summary>
    /// Each entry has a key and a JSON string representing the value
    /// </summary>
    [Serializable]
    public class SaveEntry
    {
        /// <summary>
        /// Saveable ID
        /// </summary>
        public string ID;
        
        /// <summary>
        /// Saveable data in JSON format
        /// </summary>
        public string JsonValue;  
    }
    

}