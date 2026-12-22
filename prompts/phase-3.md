Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 3 for finding {{FINDING_ID}}: build the new side. The old side stays live.

1. Make the Keep tests run against both sides of the seam. Add an empty replacement class. Red.
2. Write the replacement until the Keep tests and the Change test are green on the new side. Green.
3. Fail closed. When the new side cannot do its job (no secret, no key, an error in a check), it refuses.
   It never falls back to the old side and never returns a default.
4. Add one switch for this control, read from configuration. Missing means the old side. A value that is not
   understood stops the application.
5. List what must exist outside the code before the switch can move: {{OUTSIDE_CHANGES}}. Do not make those changes.

Done when: both sides pass the Keep tests, only the new side passes the Change test, and the switch still points at the old side.
