Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 2 for finding {{FINDING_ID}}: cut the seam. Behaviour must not change.

1. Name the one thing the callers need (a secret, a signature, a yes or no). Write an interface with only that.
   A seam has at most two members. If it needs a third, it is two seams.
2. If the seam and the old code both use shared types (data types, a logger port), move those first, on their own,
   to a file above both sides.
3. Move the old code behind the interface as `Legacy{{CONTROL}}`, word for word, in its own file in the folder that
   holds old code and nothing else (`OldSide/{{CONTROL}}.cs` in the sample). One file per control, so retiring it is
   deleting a file. Only the class line (its name and the interface it implements) and the namespace change.
   If the old code takes something the seam should not carry (a seed, a clock), it takes it when it is built and the
   wiring supplies it. That is the only other change allowed to the old code. The seam does not grow to carry it.
4. Make every caller ask the interface. Tests are callers: they ask the seam through the wiring and no assertion
   changes. A test that reads something the interface does not carry (a constant on the old class) reads the same
   value through the seam, and the commit message says so. The wiring (`Swap.cs` in the sample) gets a factory that
   returns the old side. There is no switch yet: that is Phase 3. No caller may reach the old code directly. Only
   the wiring names a side.
5. If the control is used by more than one application, put the interface and both sides in {{SHARED_PACKAGE}}.
6. Run everything. The count of each kind is what it was after Phase 1, guards aside: Keep tests are green, the
   pinned value is unchanged, the Change test is still red. The seam guards are green: at most two members to a seam, callers take
   seams and never a side, only the wiring names a side. If there are none yet, write them, each with its twin.
7. Set the File cell of the finding's row in `findings.md` to the file of step 3. The row's state does not change.

Done when: only the wiring names the old side, and the diff contains moves and nothing else, apart from the changes
steps 3 and 4 allow and the File cell of step 7.
