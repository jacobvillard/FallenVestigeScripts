using UnityEngine;

/// <summary>
/// Command for building in the game [Obsolete]
/// </summary>
public class BuildCommand 
{
    private Vector3 _position;
    private GameObject _blockPrefab;

    /// <summary>
    /// Command that sets the build data to be used
    /// </summary>
    /// <param name="position">The position of the prefab to build</param>
    /// <param name="blockPrefab">The prefab to build</param>
    public BuildCommand(Vector3 position, GameObject blockPrefab)
    {
        _position = position;
        _blockPrefab = blockPrefab;
    }
    
    /// <summary>
    /// Build the block at the given position
    /// </summary>
    public void Execute()
    {
        Buildgenrator.Instance.BuildABlock(_position,_blockPrefab);
    }
}
