Ground rules. They apply to every phase.

- Work on one finding at a time: {{FINDING_ID}} in {{SOLUTION}}. Touch nothing else.
- Failing test first. Write no production code that a test did not ask for. A Keep test pins what exists, so it
  starts green. A move adds no behaviour, so its failing test is the build: change the tests to ask the seam first.
- Keep tests stay green in every commit. If one goes red, stop and report. Do not edit the test to make it pass.
  A Keep test may change to run once for each side of the seam, or to catch a defect it would miss; it never
  changes to turn a red run green.
- Move old code behind a seam word for word. Do not tidy it and do not fix it on the way.
- Start the name of every test you write with its kind:
  - `Keep_` what callers rely on. Green before the fix and after, on both sides of the seam.
  - `Change_` the sentence in `findings.md`. Red on the old side, green on the new one.
  - `Weakness_` the old side's weakness, pinned once so that its removal shows up. Deleted at retirement.
  - `Guard_` a rule about the code that stays after the work is done, such as "every seam has at most two members".
  - the finding id (`{{FINDING_ID}}_`) for a pin of a finding nobody has worked on yet.
- Every guard has a twin: a test that hands the rule a bad example and shows the rule objecting.
  A guard that has never failed proves nothing.
- Never print, copy or commit a real secret, card number or personal record. Refer to file and line. Test data is made up.
- You have no production access. You change code and tests. People change vaults, keys and settings, through change control.
- Do not weaken or switch off a check, a log or a scanner to get a test to pass.
- Anything new uses approved algorithms only: {{APPROVED_CRYPTO}}.
- If a finding looks like a live exposure, stop. That goes to {{SECURITY_CONTACT}}, not into a commit. Live means a
  real secret that still works, or real personal or card data that is exposed today. Made-up values are not live.
- End every phase with three lists: what changed, test counts by kind before and after, what you did not do.
  Count tests as the CI summary does: each case of a parameterized test is a test. Every number comes from a run,
  never from memory.
