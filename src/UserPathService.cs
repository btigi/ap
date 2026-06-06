using System.Runtime.Versioning;

namespace ap;

[SupportedOSPlatform("windows")]
internal class UserPathService
{
    public static string NormalizeDirectory(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        { 
            throw new ArgumentException("Path cannot be empty.");
        }

        var fullPath = Path.GetFullPath(path.Trim().TrimEnd('"'));
        return fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
    }

    public IReadOnlyList<string> ListUserEntries()
    {
        var path = Environment.GetEnvironmentVariable("Path", EnvironmentVariableTarget.User) ?? string.Empty;
        return SplitPath(path);
    }

    public AddResult Add(string directory)
    {
        var normalized = NormalizeDirectory(directory);

        if (!Directory.Exists(normalized))
        { 
            throw new DirectoryNotFoundException($"Directory not found: {normalized}");
        }

        if (ExistsInPath(normalized))
        { 
            return new AddResult(false, normalized);
        }

        var entries = ListUserEntries().ToList();
        entries.Add(normalized);
        SaveUserEntries(entries);

        return new AddResult(true, normalized);
    }

    public bool Remove(string directory)
    {
        var normalized = NormalizeDirectory(directory);
        var entries = ListUserEntries().ToList();
        var originalCount = entries.Count;

        entries.RemoveAll(entry =>string.Equals(NormalizeDirectory(entry), normalized, StringComparison.OrdinalIgnoreCase));

        if (entries.Count == originalCount)
        { 
            return false;
        }

        SaveUserEntries(entries);
        return true;
    }

    bool ExistsInPath(string normalizedDirectory)
    {
        foreach (var scope in new[] { EnvironmentVariableTarget.User, EnvironmentVariableTarget.Machine })
        {
            var path = Environment.GetEnvironmentVariable("Path", scope) ?? string.Empty;
            foreach (var entry in SplitPath(path))
            {
                if (string.Equals(NormalizeDirectory(entry), normalizedDirectory, StringComparison.OrdinalIgnoreCase))
                { 
                    return true;
                }
            }
        }

        return false;
    }

    static IReadOnlyList<string> SplitPath(string path) => path.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    static void SaveUserEntries(IReadOnlyList<string> entries)
    {
        var value = string.Join(';', entries);
        Environment.SetEnvironmentVariable("Path", value.Length > 0 ? value : null, EnvironmentVariableTarget.User);
    }
}

internal readonly record struct AddResult(bool Added, string Directory);