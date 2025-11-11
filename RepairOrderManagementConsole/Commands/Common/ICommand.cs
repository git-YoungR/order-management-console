namespace RepairOrderManagementConsole.Commands.Common;

public interface ICommand
{
    string Name { get; }
    Task ExecuteAsync(string[] args);
    string Description { get; }
}