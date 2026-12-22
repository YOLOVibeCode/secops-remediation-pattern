Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 1 for finding {{FINDING_ID}}: pin. Change no production code.

1. Find every caller of the code named in the finding. List them.
2. Write Keep tests: what the callers rely on today and must still get after the fix. Test what the other party
   observes (the receiver accepts the request, the right caller gets in, the wrong one does not). Do not pin the
   weakness itself, except once, as a test named `Weakness_...`, so that its removal shows up later.
3. Where the old output is an exact value that another system checks, capture it from the running code and pin it.
4. Write the Change test: the sentence from `findings.md`, as a test. It must fail today. Leave it failing.

Done when: Keep tests are green, the Change test is red for the reason in the finding, and no file under {{SOURCE_ROOT}} changed.
