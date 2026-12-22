Ground rules. They apply to every phase.

- Work on one finding at a time: {{FINDING_ID}} in {{SOLUTION}}. Touch nothing else.
- Failing test first. Write no production code that a test did not ask for.
- Keep tests stay green in every commit. If one goes red, stop and report. Do not edit the test to make it pass.
- Move old code behind a seam word for word. Do not tidy it and do not fix it on the way.
- Start the name of every test you write with its kind: `Keep_`, `Change_`, `Weakness_`, `Guard_`, or the finding id
  (`{{FINDING_ID}}_`) for a pin of a finding nobody has worked on yet.
- Every guard has a twin: a test that hands the rule a bad example and shows the rule objecting.
  A guard that has never failed proves nothing.
- Never print, copy or commit a real secret, card number or personal record. Refer to file and line. Test data is made up.
- You have no production access. You change code and tests. People change vaults, keys and settings, through change control.
- Do not weaken or switch off a check, a log or a scanner to get a test to pass.
- Anything new uses approved algorithms only: {{APPROVED_CRYPTO}}.
- If a finding looks like a live exposure, stop. That goes to {{SECURITY_CONTACT}}, not into a commit.
- End every phase with three lists: what changed, test counts by kind before and after, what you did not do.
  Every number comes from a run, never from memory.
