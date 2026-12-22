Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 2 for finding {{FINDING_ID}}: cut the seam. Behaviour must not change.

1. Name the one thing the callers need (a secret, a signature, a yes or no). Write an interface with only that.
   A seam has at most two members. If it needs a third, it is two seams.
2. If the seam and the old code both use shared types (data types, a logger port), move those first, on their own,
   to a file above both sides.
3. Move the old code behind the interface as `Legacy{{CONTROL}}`, word for word, in its own file in the folder that
   holds old code and nothing else (`OldSide/` in the sample). One file per control, so retiring it is deleting a file.
   If the old code takes something the seam should not carry (a seed, a clock), it takes it when it is built and the
   wiring supplies it. That is the only change allowed to the old code. The seam does not grow to carry it.
4. Make every caller ask the interface. Tests are callers: they ask the seam through the wiring and no assertion
   changes. No caller may reach the old code directly. Only the wiring (`Swap.cs` in the sample) names a side.
5. If the control is used by more than one application, put the interface and both sides in {{SHARED_PACKAGE}}.
6. Run everything. The count of each kind is what it was after Phase 1, guards aside: Keep tests are green, the
   pinned value is unchanged, the Change test is still red. The seam guards are green: at most two members to a seam, callers take
   seams and never a side, only the wiring names a side. If there are none yet, write them, each with its twin.

Done when: the old code has exactly one caller, its adapter, and the diff contains moves and nothing else, apart from
the one change step 3 allows.
