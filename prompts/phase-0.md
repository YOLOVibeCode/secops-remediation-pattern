Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 0 for {{SOLUTION}}. Change no production code.

1. Build the solution and run every existing test. Report the counts. If the build is not clean, stop there.
2. Add one smoke test for {{ENTRY_POINT}} that runs without any outside system.
3. Read {{SCAN_REPORT}} and the code. Write `findings.md`: one row per finding with an id, its class, the file it is in,
   and one sentence that says what must be true when it is fixed. Write that sentence so a test can check it.
4. Mark each row "as found". Do not rank them and do not fix any.

Done when: the build is clean, the smoke test is green, and every row has a property a test can check.
