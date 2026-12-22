using System.Text.RegularExpressions;

namespace Acme.OrderDesk.Tests.Guards;

/// <summary>
/// The anti-patterns that have a shape the source shows. The rest are guarded by their Change tests, which stay.
/// Each rule has a twin test that shows it matching a bad example and leaving a good one alone.
/// </summary>
internal static class AntiPatterns
{
    /// <summary>A secret-looking name assigned a string literal.</summary>
    public static readonly Regex CredentialLiteral = new("(?i)(key|password|secret)[^\\n;]*=\\s*\"[^\"]+\"");

    /// <summary>The general-purpose random generator, which is predictable.</summary>
    public static readonly Regex PredictableRandom = new("""
        \bnew\s+Random\s*\(|\bRandom\.Shared\b
        """);

    /// <summary>Markup written into a string and joined to other text with +.</summary>
    public static readonly Regex MarkupJoinedToText = new("""
        "[^"\n]*<[a-zA-Z/][^"\n]*"\s*\+|\+\s*"[^"\n]*<[a-zA-Z/]
        """);
}
