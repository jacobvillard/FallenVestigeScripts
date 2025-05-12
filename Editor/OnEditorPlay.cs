using System.Collections;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>
/// Script runs as soon as the Editor loads to allow to switch to main menu for the save system.
/// </summary>
[InitializeOnLoad] 
public class OnEditorPlay 
{
    /// <summary>
    /// Constructor
    /// </summary>
    static OnEditorPlay()
    {
        // Subscribe to the play mode state change event
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    /// <summary>
    /// On play mode state changed
    /// </summary>
    /// <param name="state">The state the mode is changing to</param>
    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        // If the editor is entering play mode
        if (state == PlayModeStateChange.ExitingEditMode) 
        {
            // Ensure the scene is the main menu
            if (SceneManager.GetActiveScene().name != "Main Menu") 
            {
                // Store the original scene path in EditorPrefs
                var currentScenePath = SceneManager.GetActiveScene().path;
                EditorPrefs.SetString("originalScenePath", currentScenePath);
                Debug.Log("Stored original scene in EditorPrefs: " + currentScenePath);

                
                // Show a dialog box with options
                int choice = EditorUtility.DisplayDialogComplex(
                    "Incorrect Scene!", 
                    "You are trying to enter Play Mode, but the active scene is not 'MainMenu'.\n\nWhat would you like to do?",
                    "Switch to MainMenu",  // Button 0
                    "Cancel Play Mode", // Button 2
                    "Continue Anyway"      // Button 1
                );
                
                // If the user clicks "Switch to MainMenu"
                if (choice == 0) 
                {
                    // Open the main menu scene
                    var scenePath = SceneUtility.GetScenePathByBuildIndex(0);
                    if(!string.IsNullOrEmpty(scenePath))
                        EditorSceneManager.OpenScene(scenePath);
                    else {
                        // If the scene is not found, exit play mode
                        Debug.LogError("Scene not found.");
                        EditorApplication.ExitPlaymode();
                    }
                    
                }
                // If the user clicks "Cancel Play Mode"
                else if (choice == 1) 
                {
                    // Exit play mode
                    EditorApplication.ExitPlaymode();
                    Debug.LogWarning("Play Mode canceled.");
                }
                
                // If the user clicks "Continue Anyway"
                else if (choice == 2) 
                {
                    // Continue to play mode
                    Debug.LogWarning("Play Mode resumed.");
                }
                
            }
            
        }
        // Play Mode is ending
        else if (state == PlayModeStateChange.ExitingPlayMode)
        {
            // Retrieve original scene path from EditorPrefs
            var storedScenePath = EditorPrefs.GetString("originalScenePath", "");

            // Restore the original scene if it was stored
            if (!string.IsNullOrEmpty(storedScenePath) && storedScenePath != SceneManager.GetActiveScene().path)
            {
                EditorApplication.delayCall += () => EditorSceneManager.OpenScene(storedScenePath);
                Debug.Log("Restoring original scene: " + storedScenePath);
            }
        }
        // Edit Mode has entered
        else if (state == PlayModeStateChange.EnteredEditMode) 
        {
            // Clear the stored scene path after restoration
            EditorPrefs.DeleteKey("originalScenePath");
        }
    }
}
