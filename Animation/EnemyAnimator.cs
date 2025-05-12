using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Handles the animation of the enemy
/// </summary>
public class EnemyAnimator : MonoBehaviour
{
    private Animator _animator;
    private NavMeshAgent _agent;
    
    /// <summary>
    /// Grabs the NavMeshAgent and the Animator components
    /// </summary>
    private void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponentInChildren<Animator>();
    }

    /// <summary>
    /// If the enemy is walking, set the walking animation to true
    /// </summary>
    private void Update()
    {
        var isWalking = _agent.velocity.sqrMagnitude > 0.1f && !_agent.isStopped;
        _animator.SetBool("Walking", isWalking);
    }
    
    /// <summary>
    /// If the enemy is attacking, set the attack animation to true
    /// </summary>
    public void Attack()
    {
        _animator.SetTrigger("Attack");
    }
    
    /// <summary>
    /// Triggers a custom animation trigger
    /// </summary>
    /// <param name="triggerName">The name of the trigger to be activated</param>
    public void CustomTrigger(string triggerName)
    {
        _animator.SetTrigger(triggerName);
    }
}
