namespace RepairOrderManagementConsole.Common;

public static class CommandHelper
{
    public static string? GetArgValue(this string[] args, string flag)
    {
        var index = Array.IndexOf(args, flag);
        if (index >= 0 && index < args.Length - 1)
            return args[index + 1];
        return null;
    }
}