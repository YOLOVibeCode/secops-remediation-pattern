Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 2 for finding {{FINDING_ID}}: cut the seam. Behaviour must not change.

1. Name the one thing the callers need (a secret, a signature, a yes or no). Write an interface with only that.
   If it needs a second method, ask whether it is two interfaces.
2. Move the old code behind the interface as `Legacy{{CONTROL}}`, word for word.
3. Make every caller ask the interface. No caller may reach the old code directly.
4. If the control is used by more than one application, put the interface and both sides in {{SHARED_PACKAGE}}.
5. Run everything. Keep tests are green, the pinned value is unchanged, the Change test is still red.

Done when: the old code has exactly one caller, its adapter, and the diff contains moves and no edits.
