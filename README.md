# SecOps remediation pattern: sample

Acme OrderDesk is a made-up application that contains one example of each of twenty-one classes of security finding.
It is the sample for the article in `article.md`.

**This code is insecure on purpose. Do not copy the `Legacy` code or `LegacyAdapters.cs` into anything real.**
Every key, password, address and card field is a made-up placeholder. The replacements are illustrations and need
a security review before they are used anywhere.

| Path | What it is |
|---|---|
| `findings.md` | The twenty-one anti-patterns, what must be true when each is fixed, and where each stands |
| `prompts/` | Ground rules and one prompt per phase, with `{{PLACEHOLDERS}}` |
| `src/Acme.OrderDesk/Legacy/AsFound.cs`, `AsFoundMore.cs` | Eighteen anti-patterns still as found |
| `src/Acme.OrderDesk/Legacy/Callers.cs` | Two callers that now go through a seam |
| `src/Acme.OrderDesk/Security/` | The seams, the old side (`LegacyAdapters.cs`), the new side (`Replacements.cs`), the list of exposed keys (`KnownKeys.cs`) and the switch (`Swap.cs`) |
| `tests/` | Keep tests, Change tests, as-found pins and a guard |

Run it with `dotnet test` (.NET 10 SDK or later).
