Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 1 for finding {{FINDING_ID}}: pin. Change no production code, except the addendum in step 1.

1. Find the code the finding names (the file is in its row in `findings.md`) and every caller of it. List the callers
   in the commit message of the Keep tests: Phase 2 needs them. If there is nothing to pin because {{SOLUTION}}
   lacks the caller, record or message type the finding is about, first add the smallest piece of application code
   that reproduces what exists today, as its own commit titled "Phase 0 addendum for {{FINDING_ID}}". It fixes nothing.
   If the code exists but nothing in {{SOLUTION}} calls it, add no caller: say "no caller in the application" in the
   commit message of the Keep tests. Phase 3 lists the missing caller among the changes outside the code.
2. Write Keep tests: what the callers rely on today and must still get after the fix. Test what the other party
   observes (the receiver accepts the request, the right caller gets in, the wrong one does not). Do not pin the
   weakness itself, except once, as a test named `Weakness_...`, so that its removal shows up later. If the finding
   already has an as-found pin, turn it into that test with the same assertion: the behaviour is pinned once.
3. Where the old output is an exact value that another system checks, capture it from the running code and pin it.
   If the new side must not return that value (a key that is the same everywhere, a signature of the old scheme), it
   is the weakness: pin it once, in the `Weakness_` test of step 2, and not again as a Keep test, which both sides
   must pass. The Keep tests pin what the other system needs of any such value, such as its form.
4. Write the Change test: the sentence from `findings.md`, as a test. It must fail today. Leave it failing.
   If the sentence is that something is refused, the test also shows a legitimate call getting through, so that a
   class that refuses everything cannot pass it. The test asks for the refusal itself (an exception, a no): a null
   or an empty result is no answer, and does not count as a refusal.
   If part of the sentence needs something the old code has nowhere to show (a log to write to), write the part you
   can, and say which part waits for Phase 3 in the commit message of the Change test: Phase 3 looks for it there.
   Do not add production code to make the rest possible.

Done when: Keep tests are green, the only red tests are the Change tests, each red for the reason in its finding, and
nothing under {{SOURCE_ROOT}} changed, apart from a Phase 0 addendum in its own commit.
