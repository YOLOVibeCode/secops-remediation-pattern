Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 3 for finding {{FINDING_ID}}: build the new side. The old side stays live.

1. Make the Keep tests run against both sides of the seam: one test for each behaviour, run once for each side,
   not a copy of it. Add an empty replacement class in its own file in the folder that holds new code (`NewSide/` in
   the sample). Every member throws: an empty class that returns a default can pass the Change test by accident.
   Run everything. Red. The failures are the Keep cases on the new side and the Change tests, and none are on the
   old side. Put the red count in the commit message. Do not commit the red state.
2. If part of the Change test waited for this phase (Phase 1 says which), write it now against the empty class. Red.
   Then write the replacement until the Keep tests and the Change test are green on the new side. Green.
3. Fail closed. When the new side cannot do its job (no secret, no key, an error in a check), it refuses.
   It never falls back to the old side and never returns a default.
4. Add the control to the switch table: one entry, one switch named for the control, read from configuration.
   Missing means the old side. A switch name or a value that is not understood stops the application, so a
   misspelled name cannot read as missing. Match names exactly: a number is not a name. If there is no switch table
   yet, write that test first and watch it fail.
5. Add the guard, with its twin: a test that fails if the anti-pattern's shape turns up anywhere except the old side
   and the findings still as found in `findings.md` (its allow-list). Only an anti-pattern with a shape the source
   shows (a banned call, a literal) gets such a rule. For the others the Change test is the guard, and it stays.
6. List what must exist outside the code before the switch can move: {{OUTSIDE_CHANGES}}. Do not make those changes.

Done when: both sides pass the Keep tests, only the new side passes the Change test, the guard is green, and the
switch still points at the old side.
