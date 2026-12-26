Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 3 for finding {{FINDING_ID}}: build the new side of {{CONTROL}}. The old side stays live.

1. Make the Keep tests run against both sides of the seam: one test for each behaviour, run once for each side,
   not a copy of it. Point the Change tests of this finding at the new side: until now they ran on the old side,
   red on purpose. Tests choose a side through the wiring, so add the control to the switch table now (step 4).
   Add an empty replacement class in its own file in the folder that holds new code (`NewSide/{{CONTROL}}.cs` in
   the sample). Run everything twice: once with every member throwing, once with every member returning a default
   (null, empty, false, zero). Red both times, and no failure is on the old side. A class that always throws passes
   a refusal case, and one that returns a default can pass a Change test by accident. So each Keep case on the new
   side must fail in at least one of the two runs, and each Change test of this finding in both. A test that does
   not is not testing anything: fix it first. Put both red counts in the commit message: the failed tests in each
   run, in total and by kind, counted again once step 3's tests are in. Do not commit the red state.
2. If part of the Change test waited for this phase (the commit message of the Change test says which), write it
   now against the empty class. Red.
3. Fail closed. When the new side cannot do its job (a secret or key that is missing, an error in a check, an input
   it does not know or cannot use), it refuses. It never falls back to the old side and never returns a default.
   Write a test for each case, with a legitimate call beside it that still gets through. A test the old side passes
   too is a `Keep_` test and runs on both sides; one that only the new side can be put through is a `Change_` test.
   Red: run both runs of step 1 again with these tests in; step 1's rules hold for them too. Then write the replacement
   until the Keep tests, the Change tests and these tests are green on the new side. Green.
4. Add the control to the switch table: one entry, one switch named for the control, read from configuration.
   Missing means the old side. A switch name or a value that is not understood stops the application, so a
   misspelled name cannot read as missing. Match names exactly, apart from letter case: a number is not a name. A
   mistyped prefix is the one thing this cannot catch: it reads as missing, so Phase 4 checks that the switch took.
   If there is no switch table yet, write that test first and watch it fail; if there is one, step 1 already added
   the entry. Either way, tests that go through every entry show that the entry exists, not that this control's
   factory reads it: add a test that sets only this control's switch and shows the factory builds the new side, and
   one that sets only another control's switch and shows it still builds the old side.
5. Add the guard, with its twin: a test that fails if the anti-pattern's shape turns up anywhere except the old side
   and the findings still as found (its allow-list: one list that the guards share, `Worklist.cs` in the sample).
   Only an anti-pattern with a shape the source shows (a banned call, a literal) gets such a rule. For the others
   the Change test is the guard, and it stays.
6. List what must exist outside the code before the switch can move: {{OUTSIDE_CHANGES}}, and what Phase 1 found
   missing, such as a caller. Do not make those changes.
7. Set the row's state in `findings.md` to "New side built, switch on the old side". It is "swapped" only when a
   person has moved the switch (Phase 4).

Done when: both sides pass the Keep tests, only the new side passes the Change test, the guard is green, the switch
still points at the old side, and the row in `findings.md` says so.
