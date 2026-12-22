using System.Text.RegularExpressions;

namespace Acme.OrderDesk.Tests.Guards;

/// <summary>
/// Code that may still hold an anti-pattern: the old side awaiting deletion, and the findings not yet through the pattern.
/// The list only ever gets shorter.
/// </summary>
internal static class Worklist
{
    private static readonly string[] AsFoundFiles = ["AsFound.cs", "AsFoundMore.cs"];

    public static bool Allows(string file) => Repo.IsUnder(file, "OldSide") || AsFoundFiles.Contains(Path.GetFileName(file));

    /// <summary>The files outside the worklist whose source matches the rule.</summary>
    public static IReadOnlyList<string> Offenders(Regex rule) => Repo.SourceFiles()
        .Where(file => !Allows(file))
        .Where(file => rule.IsMatch(File.ReadAllText(file)))
        .Select(file => Path.GetFileName(file))
        .ToList();
}
