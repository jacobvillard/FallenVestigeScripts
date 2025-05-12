using Inventory.Button;
using UnityEditor;
using UnityEngine;

namespace Inventory.Editor {
    
    /// <summary>
    /// This is the custom editor for the InventoryBtn script to add custom fields to the inspector
    /// </summary>
    [CustomEditor(typeof(InventoryBtn))]
    public class InventoryBtnEditor : UnityEditor.Editor
    {
        // Serialized properties
        private SerializedProperty _holdThreshold; 
        private SerializedProperty _spriteImage;
        private SerializedProperty _quantityText;
        private SerializedProperty _buttonOutline;
        private SerializedProperty _index;

        private void OnEnable()
        {
            // Link the serialized properties
            _holdThreshold = serializedObject.FindProperty("holdThreshold");
            _spriteImage = serializedObject.FindProperty("spriteImage");
            _quantityText = serializedObject.FindProperty("quantityText");
            _buttonOutline = serializedObject.FindProperty("buttonOutline");
            _index = serializedObject.FindProperty("index");
        }

        /// <summary>
        /// Draw the custom inspector for the InventoryBtn script
        /// </summary>
        public override void OnInspectorGUI()
        {
            // Draw the default Button inspector
            DrawDefaultInspector();
            
            // Add a space
            EditorGUILayout.HelpBox("Custom Inventory Button Fields", MessageType.Info);

            // Start tracking changes for serialized properties
            serializedObject.Update();

            // Apply changes to serialized properties
            serializedObject.ApplyModifiedProperties();
        }
    }
}