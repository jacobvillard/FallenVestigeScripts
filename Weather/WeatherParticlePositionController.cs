using Managers.SingletonManagers;
using UnityEngine;

/// <summary>
/// Weather particle position controller
/// </summary>
public class WeatherParticlePositionController : MonoBehaviour
{
    private Transform _player;
    [Range(2f, 20f)][SerializeField] private float particleOffsetY = 2f; // How high above the player the particles should be.
    [Range(10f, 100f)][SerializeField] private float followSpeed = 100f; // Using 10 causes the particles to do some funky stuff, keep at 100.

    /// <summary>
    /// Grab the player transform
    /// </summary>
    private void Start()
    {
        _player = GameManager.Instance.player.transform;
    }
    
    /// <summary>
    /// Move the particles to the player position
    /// </summary>
    private void LateUpdate()
    {
        var playerPosition = _player.position;
        var targetPosition = new Vector3(playerPosition.x, playerPosition.y + particleOffsetY, playerPosition.z);
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
    }
}