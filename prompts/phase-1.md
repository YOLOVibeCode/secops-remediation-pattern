Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 1 for finding {{FINDING_ID}}: pin. Change no production code.

1. Find every caller of the code named in the finding. List them. If there is nothing to pin because {{SOLUTION}}
   lacks the caller, record or message type the finding is about, first add the smallest piece of application code
   that reproduces what exists today, as its own commit titled "Phase 0 addendum for {{FINDING_ID}}". It fixes nothing.
2. Write Keep tests: what the callers rely on today and must still get after the fix. Test what the other party
   observes (the receiver accepts the request, the right caller gets in, the wrong one does not). Do not pin the
   weakness itself, except once, as a test named `Weakness_...`, so that its removal shows up later. If the finding
   already has an as-found pin, turn it into that test with the same assertion: the behaviour is pinned once.
3. Where the old output is an exact value that another system checks, capture it from the running code and pin it.
4. Write the Change test: the sentence from `findings.md`, as a test. It must fail today. Leave it failing.
   If part of the sentence needs something the old code has nowhere to show (a log to write to), write the part you
   can, and say which part waits for Phase 3. Do not add production code to make the rest possible.

Done when: Keep tests are green, the only red tests are the Change tests, each red for the reason in its finding, and
nothing under {{SOURCE_ROOT}} changed, apart from a Phase 0 addendum in its own commit.
