# SecOps remediation pattern: sample

Acme OrderDesk is a made-up application that contains one example of each of twenty-one classes of security finding.
It is the sample for the article in `article.md`.

**This code is insecure on purpose. Do not copy anything under `Legacy/` or `Security/OldSide/` into anything real.**
Every key, password, address and card field is a made-up placeholder. The replacements are illustrations and need
a security review before they are used anywhere.

| Path | What it is |
|---|---|
| `findings.md` | The twenty-one anti-patterns, what must be true when each is fixed, and where each stands |
| `prompts/` | Ground rules and one prompt per phase, with `{{PLACEHOLDERS}}` |
| `src/Acme.OrderDesk/Legacy/` | The application. Its anti-patterns are as found, except where a caller now asks a seam |
| `src/Acme.OrderDesk/Security/Seams.cs` | The seams: one small interface for each thing a caller needs |
| `src/Acme.OrderDesk/Security/OldSide/` | The old way, moved behind its seam word for word. One file per control, deleted at retirement |
| `src/Acme.OrderDesk/Security/NewSide/` | The new way, behind the same seam. One file per control |
| `src/Acme.OrderDesk/Security/Swap.cs` | The switch (one per control, read from configuration) and the only code that names both sides |
| `tests/` | Keep tests, Change tests, Weakness tests, as-found pins, and guards |

Run it with `dotnet test` (.NET 10 SDK or later). CI runs the same on Linux and Windows and prints the count of each
kind of test in the run summary.

## The test kinds

The kind of a test is the start of its name, and a guard fails if a test does not say which kind it is.

- `Keep_` what callers rely on. Green before the fix and after, on both sides of the seam.
- `Change_` the sentence in `findings.md`. Red on the old side, green on the new one.
- `Weakness_` the old side's weakness, pinned once so that its removal shows up. Deleted at retirement.
- `AP08_` an as-found pin for a finding that has not been through the pattern yet.
- `Guard_` a rule about the code that stays after the work is done, such as "every seam has at most two members".
