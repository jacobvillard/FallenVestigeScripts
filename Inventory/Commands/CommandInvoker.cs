using ICommand = Managers.Interfaces.ICommand;
using Interfaces_ICommand = Managers.Interfaces.ICommand;

namespace Inventory.Commands {
    
    /// <summary>
    /// Command invoker class
    /// </summary>
    public class CommandInvoker
    {
        //Execute the command
        public bool ExecuteCommand(ICommand command)
        {
            return command.Execute();
        }
    
    }
    
}
