using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// This class extracts trees from a terrain and creates prefabs for them.
/// </summary>
public class ExtractTreesFromTerrain : EditorWindow
{
    //Unity terrain object
    private UnityEngine.Terrain terrain;

    [MenuItem("Tools/Extract Trees from Terrain")]
    public static void ShowWindow()
    {
        GetWindow<ExtractTreesFromTerrain>("Extract Trees");
    }

    /// <summary>
    /// On gui, create the editor window
    /// </summary>
    void OnGUI()
    {
        GUILayout.Label("Extract Trees from Terrain", EditorStyles.boldLabel);
        
        terrain = (UnityEngine.Terrain)EditorGUILayout.ObjectField("Terrain", terrain, typeof(UnityEngine.Terrain), true);

        if (GUILayout.Button("Extract Trees"))
        {
            if (terrain != null)
            {
                ExtractTrees();
            }
            else
            {
                Debug.LogError("Please assign a terrain.");
            }
        }
    }

    /// <summary>
    /// Extracts trees from the terrain and creates prefabs for them.
    /// </summary>
    void ExtractTrees()
    {

        TerrainData terrainData = terrain.terrainData;
        TreeInstance[] trees = terrainData.treeInstances;
        TreePrototype[] treePrototypes = terrainData.treePrototypes;

        if (trees.Length == 0)
        {
            Debug.LogWarning("No trees found on this terrain.");
            return;
        }

        for (int i = 0; i < trees.Length; i++)
        {
            var tree = trees[i];
            
            var treePrefab = (GameObject)PrefabUtility.InstantiatePrefab(treePrototypes[tree.prototypeIndex].prefab);
            if (treePrefab == null) continue;

            var worldPosition = Vector3.Scale(tree.position, terrainData.size) + terrain.transform.position;
            var rotation = Quaternion.Euler(0, tree.rotation * Mathf.Rad2Deg, 0);
            var scale = new Vector3(tree.widthScale, tree.heightScale, tree.widthScale);

            GameObject newTree = Instantiate(treePrefab, worldPosition, rotation);
            newTree.transform.localScale = scale;
        }


    }
}
