Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 4 for finding {{FINDING_ID}}: swap, then retire. Each step is its own commit.

1. Prepare the change for {{ENVIRONMENT}}: the switch value, the tests to run after it, and the way back (the same
   switch). The Keep tests pass on either side, so also run the Change test: only the new side passes it, so it shows
   that the switch took. A mistyped switch prefix is not an error, it reads as missing. A person makes the change.
   When they say it is made and the Change test passes, set the row's state in `findings.md` to
   "Swapped, old side still present".
2. After the agreed window with no failures, write the retirement: delete the old side's file (`Legacy{{CONTROL}}`),
   the control's entry in the switch table and the `Weakness_...` test, and take the old side out of the Keep tests.
   The Keep tests and the Change test stay.
3. Write the list for {{SECURITY_CONTACT}}: every secret the old side held. Each one was exposed and stays exposed
   until it is revoked, wherever it is stored now.
4. The guard was added in Phase 3 with the old side on its allow-list. Shorten the list: it only ever gets shorter.
5. Set the row's state in `findings.md` to "Closed", add the name of the Change test, and set the File cell to the
   file of the new side.

Done when: the old side is gone from the code, its secrets are on the revocation list, and the guard is green.
