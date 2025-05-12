using Managers.Interfaces;
using UnityEngine;

/// <summary>
/// Handles the cooldown logic for commands. [Obsolete]
/// </summary>
public class CoolDown : Commander
{
    private float _coolDownTime;
    private float _lastExeceutedTime;
    
    /// <summary>
    /// The cooldown command
    /// </summary>
    /// <param name="command">The command that is being called</param>
    /// <param name="coolDownTime">The cooldown length</param>
    public CoolDown (ICommand command,float coolDownTime): base(command)
    {
        _coolDownTime = coolDownTime;
    }

    /// <summary>
    /// Execute the command if the cooldown time has passed
    /// </summary>
    public override void Execute()
    {
        if (Time.time - _lastExeceutedTime > _coolDownTime)
        {
          _decoratedCommand.Execute();
          _lastExeceutedTime = Time.time;
        }
    }
}
