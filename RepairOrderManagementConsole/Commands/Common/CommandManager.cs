namespace RepairOrderManagementConsole.Commands.Common;

public class CommandManager
{
    private readonly IEnumerable<ICommand> _commands;

    public CommandManager(IEnumerable<ICommand> commands)
    {
        _commands = commands;
    }

    public async Task<bool> ExecuteAsync(string input)
    {
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return false;
        }

        var commandName = parts[0];
        var args = parts.Skip(1).ToArray();
        var command = _commands.FirstOrDefault(c => c.Name.ToLower() == commandName.ToLower());

        if (command == null)
        {
            Console.WriteLine("Invalid command.");
            return false;
        }

        await command.ExecuteAsync(args);
        return true;
    }
}