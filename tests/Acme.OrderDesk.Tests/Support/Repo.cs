namespace Acme.OrderDesk.Tests;

/// <summary>Finds the repository from the test run, so guards can read the source they guard.</summary>
internal static class Repo
{
    public static string Root()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "src")) && Directory.Exists(Path.Combine(dir.FullName, "prompts")))
                return dir.FullName;
        throw new InvalidOperationException("Repository root not found.");
    }

    /// <summary>Every C# file under src, without build output.</summary>
    public static IEnumerable<string> SourceFiles() =>
        Directory.EnumerateFiles(Path.Combine(Root(), "src"), "*.cs", SearchOption.AllDirectories)
            .Where(f => !IsUnder(f, "bin") && !IsUnder(f, "obj"));

    public static bool IsUnder(string file, string folder) => file.Replace('\\', '/').Contains("/" + folder + "/");
}
