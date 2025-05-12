using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// A custom editor window for placing objects in the scene.
/// </summary>
public class ObjectPlacerWindow : EditorWindow
{
    /// List of GameObjects to place
    private List<GameObject> objectsToPlace = new List<GameObject>();
    
    /// Radius for placement
    private float placementRadius = 5f;
    
    /// Color of the brush
    private Color brushColor = new Color(0f, 0.5f, 1f, 0.3f); // Light blue and semi-transparent
    
    /// Amount of objects to place at once
    private int amountToPlace = 1;
    
    /// Minimum and maximum scale for the objects
    private float minScale = 0.1f;
    
    /// Maximum scale for the objects
    private float maxScale = 10f;
    
    /// Parent prefab for the placed objects
    private GameObject _parentPrefab;
    

    /// <summary>
    /// Shows the custom editor window.
    /// </summary>
    /// <returns></returns>
    [MenuItem("Tools/Object Placer")]
    public static void ShowWindow()
    {
        GetWindow<ObjectPlacerWindow>("Object Placer");
    }

    /// <summary>
    /// OnGUI method for the custom editor window.
    /// </summary>
    /// <returns></returns>
    private void OnGUI()
    {
        //Set the label for the window
        GUILayout.Label("Object Placer", EditorStyles.boldLabel);

        // Display the list of prefabs
        EditorGUILayout.LabelField("Objects to Place:");
        int newCount = Mathf.Max(0, EditorGUILayout.IntField("Number of Objects", objectsToPlace.Count));

        // Adjust the list size if needed
        while (newCount > objectsToPlace.Count)
            objectsToPlace.Add(null);
        while (newCount < objectsToPlace.Count)
            objectsToPlace.RemoveAt(objectsToPlace.Count - 1);

        // Display each GameObject field
        for (int i = 0; i < objectsToPlace.Count; i++)
        {
            objectsToPlace[i] = (GameObject)EditorGUILayout.ObjectField($"Object {i + 1}", objectsToPlace[i], typeof(GameObject), false);
        }

        // Display the placement radius, brush color, amount to place and parent prefab
        placementRadius = EditorGUILayout.FloatField("Placement Radius", placementRadius);
        brushColor = EditorGUILayout.ColorField("Brush Color", brushColor);
        amountToPlace = EditorGUILayout.IntField("Amount to Place", amountToPlace);
        _parentPrefab = (GameObject)EditorGUILayout.ObjectField("Parent Prefab", _parentPrefab, typeof(GameObject), true);

        // Scale bounds with clamping between 0.1f and 10f
        minScale = Mathf.Clamp(EditorGUILayout.FloatField("Min Scale", minScale), 0.1f, 10f);
        maxScale = Mathf.Clamp(EditorGUILayout.FloatField("Max Scale", maxScale), 0.1f, 10f);

        // Display help box if there are objects to place
        if (objectsToPlace.Count > 0)
        {
            EditorGUILayout.HelpBox("Click in the Scene view to place objects at random points within the radius.", MessageType.Info);
            EditorGUILayout.HelpBox("Hold SHIFT and Left Click to delete an object from the scene.", MessageType.Info);
        }
    }

    /// <summary>
    /// OnEnable method to register the Scene view GUI callback.
    /// </summary>
    /// <returns></returns>
    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    /// <summary>
    /// OnDisable method to unregister the Scene view GUI callback.
    /// </summary>
    /// <returns></returns>
    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    /// <summary>
    /// OnSceneGUI method to handle object placement in the Scene view.
    /// </summary>
    /// <param name="sceneView"></param>
    /// <returns></returns>
    private void OnSceneGUI(SceneView sceneView)
    {
        //Return if there are no objects to place
        if (objectsToPlace == null || objectsToPlace.Count == 0) return;

        //Handle the event when the mouse is clicked
        Event e = Event.current;
        
        //Raycast from the mouse position to the world
        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

        //Check if the ray hits a collider
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, ~0))
        {
            // Draw the placement radius as a circle in the Scene view
            Handles.color = brushColor;
            Handles.DrawSolidDisc(hit.point, Vector3.up, placementRadius);

            // Handle object deletion with Shift + Left Click
            if (e.type == EventType.MouseDown && e.button == 0 && e.shift)
            {
                // Get the object under the mouse cursor
                GameObject hitObject = hit.collider.gameObject;
                
                // For each prefab in the list
                foreach (GameObject prefab in objectsToPlace)
                {
                    // Check if the hit object is a prefab instance of the prefab in the list
                    if (PrefabUtility.GetCorrespondingObjectFromSource(hitObject) == prefab)
                    {
                        //Destroy the object
                        Undo.DestroyObjectImmediate(hitObject);
                        e.Use();
                        return;
                    }
                }
            }

            // Handle object placement with Left Click
            if (e.type == EventType.MouseDown && e.button == 0 && !e.alt && !e.shift)
            {
                // Check if the hit object has a TerrainCollider or MeshCollider
                if (hit.collider is TerrainCollider || hit.collider is MeshCollider)
                {
                    for (int i = 0; i < amountToPlace; i++)
                    {
                        // Randomly pick an object from the list
                        GameObject objectToPlace = objectsToPlace[Random.Range(0, objectsToPlace.Count)];
                        if (objectToPlace == null) continue;

                        // Generate a random scale within the specified bounds
                        var randomScale = Random.Range(minScale, maxScale);
                        var randomRotation = Random.rotation;

                        // Generate a random offset within the specified radius
                        Vector3 randomOffset = Random.insideUnitSphere * placementRadius;
                        randomOffset.y = 0; // Keep the object on the horizontal plane

                        // Calculate the spawn position
                        Vector3 spawnPosition = hit.point + randomOffset;

                        // Raycast down to align the object with the terrain height at the offset position
                        if (Physics.Raycast(new Vector3(spawnPosition.x, spawnPosition.y + 1000f, spawnPosition.z), Vector3.down, out RaycastHit groundHit, Mathf.Infinity, ~0))
                        {
                            spawnPosition.y = groundHit.point.y;
                        }
                        
                        // Instantiate the object at the calculated position with random scale and rotation
                        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(objectToPlace);
                        obj.transform.position = spawnPosition;
                        obj.transform.localScale = new Vector3(randomScale, randomScale, randomScale);
                        obj.transform.rotation = randomRotation;
                        
                        // Set the parent of the object if a parent prefab is specified
                        if (_parentPrefab != null)
                        {
                            obj.transform.parent = _parentPrefab.transform;
                        }
                        
                        // Register the object creation for undo
                        Undo.RegisterCreatedObjectUndo(obj, "Place Object");
                        
                        // Place the object in the scene
                        e.Use();
                    }
                }
            }

            // Repaint the Scene view to keep the brush visible
            SceneView.RepaintAll();
        }
    }
}
