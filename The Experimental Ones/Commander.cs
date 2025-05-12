using Managers.Interfaces;

/// <summary>
/// Commander class that serves as a base for all command decorators. [Obsolete]
/// </summary>
public abstract class Commander
{
   // TODO: [RenameVariables]
   protected ICommand _decoratedCommand;

   /// <summary>
   /// The commander command to be used
   /// </summary>
   /// <param name="decoratedCommand">The command that is being decorated</param>
   protected Commander(ICommand decoratedCommand)
   {
      _decoratedCommand = decoratedCommand;
   }
   
   /// <summary>
   /// The execute method that will be used to execute the command
   /// </summary>
   /// <exception cref="NotImplementedException">Not implemented</exception>
   public virtual void Execute()
   {
      throw new System.NotImplementedException();
   }
}
