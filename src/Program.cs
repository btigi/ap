using System.Runtime.Versioning;
using ap;

[assembly: SupportedOSPlatform("windows")]

const int ExitSuccess = 0;
const int ExitUsage = 1;
const int ExitFailure = 2;

if (args.Length == 0)
{
    PrintUsage();
    return ExitUsage;
}

var service = new UserPathService();

try
{
    return args[0].ToLowerInvariant() switch
    {
        "add" => RunAdd(service, args),
        "remove" => RunRemove(service, args),
        "list" => RunList(service, args),
        _ => UnknownCommand(args[0]),
    };
}
catch (UnauthorizedAccessException ex)
{
    Console.Error.WriteLine($"Access denied: {ex.Message}");
    return ExitFailure;
}
catch (IOException ex)
{
    Console.Error.WriteLine($"Failed to update PATH: {ex.Message}");
    return ExitFailure;
}

static int RunAdd(UserPathService service, string[] args)
{
    if (args.Length != 2)
    {
        Console.Error.WriteLine("Usage: ap add <directory>");
        return ExitUsage;
    }

    try
    {
        var result = service.Add(args[1]);
        if (result.Added)
        {
            Console.WriteLine($"Added to user PATH: {result.Directory}");
        }
        else
        {
            Console.WriteLine($"Already in PATH: {result.Directory}");
        }
    }
    catch (DirectoryNotFoundException ex)
    {
        Console.Error.WriteLine(ex.Message);
        return ExitUsage;
    }
    catch (ArgumentException ex)
    {
        Console.Error.WriteLine(ex.Message);
        return ExitUsage;
    }

    return ExitSuccess;
}

static int RunRemove(UserPathService service, string[] args)
{
    if (args.Length != 2)
    {
        Console.Error.WriteLine("Usage: ap remove <directory>");
        return ExitUsage;
    }

    try
    {
        if (!service.Remove(args[1]))
        {
            Console.Error.WriteLine($"Not in user PATH: {UserPathService.NormalizeDirectory(args[1])}");
            return ExitUsage;
        }
    }
    catch (ArgumentException ex)
    {
        Console.Error.WriteLine(ex.Message);
        return ExitUsage;
    }

    Console.WriteLine($"Removed from user PATH: {UserPathService.NormalizeDirectory(args[1])}");
    return ExitSuccess;
}

static int RunList(UserPathService service, string[] args)
{
    if (args.Length != 1)
    {
        Console.Error.WriteLine("Usage: ap list");
        return ExitUsage;
    }

    var entries = service.ListUserEntries();
    if (entries.Count == 0)
    {
        Console.WriteLine("(none)");
        return ExitSuccess;
    }

    foreach (var entry in entries)
        Console.WriteLine(entry);

    return ExitSuccess;
}

static int UnknownCommand(string command)
{
    Console.Error.WriteLine($"Unknown command: {command}");
    PrintUsage();
    return ExitUsage;
}

static void PrintUsage()
{
    Console.WriteLine("ap add <directory>");
    Console.WriteLine("ap remove <directory>");
    Console.WriteLine("ap list");
}