using Enemies;
using Managers.SingletonManagers;
using UnityEngine;

/// <summary>
/// Disable the ESM when the player is far away
/// </summary>
public class StateMachineDisabler : MonoBehaviour
{
    [SerializeField] private float disableDistance = 100f;
    [SerializeField] private float checkInterval = 2f;

    private EnemyStateMachine _enemyStateMachine;
    private Transform _playerTransform;
    private Transform _myTransform;
    private float _sqrDisableDistance;

    /// <summary>
    /// Grabs and assigns the relevant references and invokes the CheckDistance method
    /// </summary>
    private void Start()
    {
        _enemyStateMachine = GetComponent<EnemyStateMachine>();
        _playerTransform = GameManager.Instance.player.transform;
        _myTransform = transform;
        _sqrDisableDistance = disableDistance * disableDistance;

        InvokeRepeating(nameof(CheckDistance), 0f, checkInterval);
    }

    /// <summary>
    /// Checks the distance between the player and the enemy and enables/disables the ESM
    /// </summary>
    private void CheckDistance()
    {
        var sqrDist = (_myTransform.position - _playerTransform.position).sqrMagnitude;
        var shouldBeEnabled = sqrDist < _sqrDisableDistance;

        if (_enemyStateMachine.enabled != shouldBeEnabled)
        {
            _enemyStateMachine.enabled = shouldBeEnabled;
        }
    }
}