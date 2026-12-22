using System.Reflection;
using System.Text.RegularExpressions;

namespace Acme.OrderDesk.Tests.Guards;

/// <summary>
/// The rules that keep the seams honest, as plain functions. A guard that has never failed proves nothing,
/// so every rule has a twin test that feeds it a bad example and expects it to object.
/// </summary>
internal static class SeamRules
{
    public const int MostMembers = 2;

    private static readonly string[] SideMarkers = ["Security.OldSide", "Security.NewSide"];

    /// <summary>Interfaces that ask a caller to depend on more than it needs.</summary>
    public static IReadOnlyList<string> TooBig(IEnumerable<Type> seams) => seams
        .Where(seam => Members(seam) > MostMembers)
        .Select(seam => $"{seam.Name} has {Members(seam)} members")
        .ToList();

    private static int Members(Type seam) =>
        seam.GetMethods().Count(m => !m.IsSpecialName) + seam.GetProperties().Length + seam.GetEvents().Length;

    /// <summary>Callers that take a concrete side where they should take a seam.</summary>
    public static IReadOnlyList<string> TakeASide(IEnumerable<Type> callers) => callers
        .SelectMany(caller => caller.GetConstructors()
            .SelectMany(constructor => constructor.GetParameters())
            .Where(parameter => SideMarkers.Any(marker => parameter.ParameterType.Namespace?.EndsWith(marker) == true))
            .Select(parameter => $"{caller.Name} takes {parameter.ParameterType.Name}"))
        .ToList();

    /// <summary>True when the source names the old side or the new side. Only the wiring may.</summary>
    public static bool NamesASide(string source) => SideMarkers.Any(source.Contains);

    /// <summary>What a test is for, from the start of its name. Null when it does not say.</summary>
    public static string? KindOf(string testName) =>
        Regex.Match(testName, "^(Keep|Change|Weakness|Guard)_") is { Success: true } named ? named.Groups[1].Value
        : Regex.IsMatch(testName, "^AP[0-9]{2}_") ? "Pin"
        : null;
}
