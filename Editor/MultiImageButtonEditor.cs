using UnityEditor;

/// <summary>
/// This class is used to create a custom editor for the MultiImageButton class.
/// </summary>
[CustomEditor(typeof(MultiImageButton))]
public class MultiImageButtonEditor : UnityEditor.Editor
{
    // Serialized property for the excluded graphics
    private SerializedProperty _excludedGraphics;

    /// <summary>
    /// OnEnable is called when the script is loaded or a value is changed in the inspector.
    /// </summary>
    private void OnEnable()
    {
        // Find the serialized property for the excluded graphics
        _excludedGraphics = serializedObject.FindProperty("ExcludedGraphics");
    }

    /// <summary>
    /// OnInspectorGUI is called to draw the custom inspector GUI.
    /// </summary>
    public override void OnInspectorGUI()
    {
        // Update the serialized object
        serializedObject.Update();
        
        // Draw the excluded graphics property field
        DrawDefaultInspector();
        
        // Apply the changes to the serialized object
        serializedObject.ApplyModifiedProperties();
    }
}