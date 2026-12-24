Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 0 for {{SOLUTION}}. Change no production code.

1. Build the solution and run every existing test. Report the counts. If the build is not clean, stop there.
2. Make CI build and test on every operating system the application runs on, and print the count of each kind of
   test in the run summary. Add the guard, with its twin, that fails on a test written under this pattern that does
   not say its kind.
3. Add one smoke test for {{ENTRY_POINT}} that runs without any outside system.
4. Read {{SCAN_REPORT}} and the code. Write `findings.md`: one row per finding with an id, its class, the file it is in,
   one sentence that says what must be true when it is fixed, and its state. Write the sentence so a test can check it.
5. Set every state to "As found". Do not rank the rows and do not fix any.

Done when: the build is clean on every operating system, the smoke test is green, and every row has a property a test can check.
