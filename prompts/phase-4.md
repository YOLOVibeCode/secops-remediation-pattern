Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 4 for finding {{FINDING_ID}}: swap, then retire. Each step is its own commit.

1. Prepare the change for {{ENVIRONMENT}}: the switch value, the Keep tests to run after it, and the way back
   (the same switch). A person makes the change.
2. After the agreed window with no failures, write the retirement: delete `Legacy{{CONTROL}}`, the switch and the
   `Weakness_...` test. The Change test stays.
3. Write the list for {{SECURITY_CONTACT}}: every secret the old side held. Each one was exposed and stays exposed
   until it is revoked, wherever it is stored now.
4. Add a guard test that fails if the anti-pattern comes back, and shorten its allow-list.
5. Mark the row in `findings.md` as closed, with the name of the Change test.

Done when: the old side is gone from the code, its secrets are on the revocation list, and the guard is green.
