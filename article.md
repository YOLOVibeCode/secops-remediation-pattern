# Remediating SecOps findings: a repeatable, prompt-driven pattern

*Five small phases, a prompt for each, and a sample application with twenty-one things wrong with it.*

A scanner flags a key in source on Monday. The fix ships on Friday, and by Saturday morning the supplier is refusing every order.

The fix was correct. The key moved to a vault, the code read it from there, and the review passed. Nobody knew that a second application signed its requests with the same key, from its own copy. The change is rolled back, the key goes back into source, and the finding stays open for another year with a note that says "risky to touch".

## Why security fixes stall

A finding says what is wrong. It does not say what depends on it being wrong.

- **The old behaviour is written down nowhere.** The only description of how a request is signed, or who a webhook lets in, is the code that does it.
- **The fix is rarely one change.** There is the code, the vault or the setting, and often another party that has to accept the new behaviour.
- **"It still works" is half a test.** A security fix has to prove two things: nothing the business relies on changed, and the weakness is gone. Most fixes prove one of them.
- **Rolling back restores the weakness.** So the rollback gets used once, and after that nobody volunteers.

This is the same shape as a modernization, and it yields to the same method. The [Web Forms modernization pattern](https://medium.com/@rvegajr/modernizing-net-web-forms-apps-a-repeatable-prompt-driven-pattern-651a71c1fb60) pins what the old code does, moves it behind an interface, builds the new code against the same tests, and swaps. This article does that for security findings. One thing is different, and it shapes every phase: in a modernization the old behaviour is the specification. Here, part of the old behaviour is the defect.

## The sample: an order desk with twenty-one things wrong

The sample is Acme OrderDesk, a small .NET library that talks to a supplier, takes webhook calls, stores orders and logs payments. It works. It also contains one example of each of twenty-one classes of finding that turn up again and again in line-of-business code.

| # | Class | File | As found in the sample | What must be true when it is fixed | State |
|---|---|---|---|---|---|
| AP01 | Secrets | `Security/OldSide/Secrets.cs` | Credentials written into source | No credential in source. A secret that cannot be read stops the call | New side built, switch on the old side |
| AP02 | Identity | `Legacy/AsFound.cs` | A user name and password in a connection string | The application signs in with a managed identity | As found |
| AP03 | Deny by default | `Security/OldSide/WebhookGate.cs` | The webhook check starts as granted | A call with no key is refused | New side built, switch on the old side |
| AP04 | Server-held credentials | `Legacy/AsFound.cs` | The supplier credential is handed to every terminal | Terminals call a server, and only the server holds the credential | As found |
| AP05 | Cryptography | `Security/OldSide/Signing.cs` | SHA-1 over key plus body, used as a signature | The signature is HMAC-SHA256 | New side built, switch on the old side |
| AP06 | Card data | `Legacy/AsFound.cs` | Card fields written to the log | Card fields are never logged or stored | As found |
| AP07 | Personal data | `Legacy/AsFound.cs` | Contact details hard-coded, and sent to an outside service | Only approved fields leave. No real person appears in source | As found |
| AP08 | Injection | `Legacy/AsFound.cs`, `Legacy/Callers.cs` | SQL and URL paths built by joining text | Values travel as parameters and encoded path segments | As found |
| AP09 | Logging | `Legacy/AsFound.cs` | Whole payloads logged | Log lines carry named fields only | As found |
| AP10 | Fail closed | `Security/OldSide/RefundApproval.cs` | An error inside a check counts as a pass | An error inside a check is a refusal | New side built, switch on the old side |
| AP11 | Object-level authorization | `Security/OldSide/OrderAccess.cs` | Any caller can read any order by its id | An order is returned only to its owner | New side built, switch on the old side |
| AP12 | Password storage | `Legacy/AsFoundMore.cs` | Passwords hashed with a fast hash and no salt | Passwords are stored with a slow, salted password hash | As found |
| AP13 | Randomness | `Security/OldSide/ResetTokens.cs` | Reset tokens from a guessable generator | Tokens come from a cryptographic random source | New side built, switch on the old side |
| AP14 | Transport | `Legacy/AsFoundMore.cs` | Every server certificate is accepted | A certificate that does not validate ends the connection | As found |
| AP15 | Path traversal | `Legacy/AsFoundMore.cs` | File names taken straight from the request | A path outside the folder is refused | As found |
| AP16 | Server-side request forgery | `Legacy/AsFoundMore.cs` | The server fetches any address it is handed | Only listed hosts are fetched | As found |
| AP17 | Cross-site scripting | `Security/OldSide/Greeting.cs` | Customer text written into the page as markup | Text is encoded on output | New side built, switch on the old side |
| AP18 | Mass assignment | `Security/OldSide/ProfileUpdates.cs` | Every posted field is copied onto the account | The caller can set named fields only | New side built, switch on the old side |
| AP19 | Error handling | `Security/OldSide/ErrorPages.cs` | The caller is shown the exception and stack trace | The caller gets a reference id, and the detail goes to the log | New side built, switch on the old side |
| AP20 | Deserialization | `Legacy/AsFoundMore.cs` | The payload names the type to create | Only known message types are read | As found |
| AP21 | Known keys | `Legacy/AsFoundMore.cs` | A vendor's quick-start key, the same in every environment, and keys that were once in source still accepted | Each environment has its own key. A key that was ever exposed is refused | As found. The new side refuses keys that were in source |

**File** is where the code the row names is today, relative to `src/Acme.OrderDesk/`. Where a finding has a new side, the as-found code is in `Security/OldSide/` and the replacement is in `Security/NewSide/` under the same file name.

**State** says how far a finding has come:

- **As found.** There is no new side yet. The code is as it was found, apart from the tests that pin it and the seam in front of it.
- **New side built, switch on the old side.** The replacement exists and its tests pass, but the switch still points at the old code, so nothing has changed for anyone.
- **Swapped, old side still present.** A person has moved the switch, so the new side is what runs. The old code is still there, and the same switch is the way back.
- **Closed.** The old side is deleted and the secrets it held are on the revocation list. The Change test stays, and the row names it.

Every key, password, address and card field in the sample is a made-up placeholder. Nine of the twenty-one have a new side built behind a switch that still points at the old side. Twelve are left as found, each pinned by a test, so the pattern can be run on them.

#### What a weak check costs

This is the webhook check, as found:

```csharp
public bool Allows(string? presentedKey)
{
    var authorized = true;
    if (!string.IsNullOrEmpty(presentedKey)) authorized = presentedKey == secrets.Get("webhook-key");
    return authorized;
}
```

A wrong key is refused. The right key gets in. Every test anyone wrote for it passes. A call with no key at all also gets in, because the answer starts as yes. The fix is four lines. The risk is the other callers: nobody can say which of them send no key today and would stop working tomorrow.

## The pattern at a glance

- **Phase 0:** a build, a smoke test and a list of findings you can trust.
- **Phase 1:** pin. Tests for what must not change, and one failing test for what must.
- **Phase 2:** cut the seam. The old code moves behind a small interface, or into a package, word for word.
- **Phase 3:** build the new side behind the same seam, against the same tests.
- **Phase 4:** swap by configuration, then retire the old side.

```
caller ──> seam (one small interface) ──┬── old side   (as found, moved word for word)
                                        └── new side   (same Keep tests, passes the Change test)
                                    one switch per control chooses the side
```

Two rules govern all of it. One finding at a time. And the old way stays reachable until the new way is proven, and is then deleted.

## Two disciplines in every phase

#### Test-driven development, with two kinds of test

A security fix needs two kinds of test, and mixing them up is the commonest way to get stuck.

- **Keep tests** say what the business relies on. They are green before the fix and green after it, on both sides of the seam.
- **Change tests** say what the finding says. They are red before the fix and green after it.

Pin the behaviour, not the weakness. A Keep test for request signing does not assert the SHA-1 bytes. It asserts what the other party observes: the receiver accepts the signature, and rejects it when the body changes.

```csharp
[Theory, InlineData(Side.Legacy), InlineData(Side.Replacement)]
public void Keep_the_receiver_accepts_what_the_signer_produces(Side side)
{
    var secrets = Secrets(side);
    var (scheme, signature) = new SupplierClient(Wiring.Signer(All(side), secrets)).SignOrder(Body);

    Assert.True(Receiver.Accepts(scheme, Body, signature, secrets.Get("supplier-api-key")));
    Assert.False(Receiver.Accepts(scheme, Body + " ", signature, secrets.Get("supplier-api-key")));
}
```

The weakness itself is pinned once, in a test whose name starts with `Weakness_`, so that its removal shows up as a deleted test and not as a surprise.

#### The interface segregation principle

A seam is one small interface that says what the caller needs and nothing about how it is done.

```csharp
public interface ISecretSource { string Get(string name); }
public interface IRequestSigner { string Scheme { get; } string Sign(string body); }
public interface IWebhookGate { bool Allows(string? presentedKey); }
```

Small seams are what make the swap small. A caller that asks for a yes or no cannot tell which side answered.

In the sample the principle is checked, not only stated. A guard test fails if a seam has more than two members, if a caller takes a side and not a seam, or if any file but the wiring (the one place that chooses a side) names a side. Each guard has a twin: a test that hands the rule a bad example and shows it objecting. A guard that has never failed proves nothing.

## The rules every prompt shares

Each phase has a prompt. All of them start by reading the same ground rules.

```text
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
```

## Phase 0: a build, a smoke test and a list you can trust

Nothing is fixed in this phase. The output is a list in which every finding carries one sentence a test can check.

```text
Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 0 for {{SOLUTION}}. Change no production code.

1. Build the solution and run every existing test. Report the counts. If the build is not clean, stop there.
2. Make CI build and test on every operating system the application runs on, and print the count of each kind of
   test in the run summary. Add the guard, with its twin, that fails on a test written under this pattern that does
   not say its kind.
3. Add one smoke test for {{ENTRY_POINT}} that runs without any outside system.
4. Read {{SCAN_REPORT}} and the code. Write `findings.md`: one row per finding with an id, its class, the file it is in,
   one sentence that says what must be true when it is fixed, and its state. Write the sentence so a test can check it.
5. Set every state to "As found". Do not rank the rows and do not fix any.

Done when: the build is clean on every operating system, the smoke test is green, and every row has a property a test can check.
```

#### What the run on the sample found

Twenty-one rows. Two of them, card data and logging, turned out to be the same line of code: a logger that writes the whole payment request. They stay separate rows because they have separate properties to prove.

## Phase 1: pin

```text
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
```

Where another system checks an exact value, capture it from the running code and pin it. The old signer in the sample is pinned to the signature it produced on the day it was found. That test protects the old side for as long as it lives.

#### What the run on the sample found

The twelve anti-patterns still on the worklist each got a pin. The injection pin is the shortest way to show a finding to someone who doubts it:

```csharp
[Fact]
public void AP08_a_quote_in_the_name_ends_the_sql_string() =>
    Assert.Equal("SELECT * FROM Orders WHERE CustomerName = 'O'Brien'",
                 new OrderRepository().FindByCustomerSql("O'Brien"));
```

## Phase 2: cut the seam

Interface it out, or package it. The old code moves behind the interface word for word, and every caller is changed to ask the interface. One change to the old code is allowed: an input the seam should not carry, such as the seed the old reset-token code took on every call, is taken when the old side is built, and the wiring supplies it.

```text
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
```

Package it when more than one application uses the control. The outage at the top of this article was two applications with one key and two copies of the signing code. One package behind one seam makes that one swap.

#### What the run on the sample found

Nine seams, nine adapters holding the old code, and two callers that no longer know how signing or checking is done. The pinned signature did not move.

## Phase 3: build the new side

```text
Read `prompts/ground-rules.md` first. Those rules apply to everything below.

Phase 3 for finding {{FINDING_ID}}: build the new side of {{CONTROL}}. The old side stays live.

1. Make the Keep tests run against both sides of the seam: one test for each behaviour, run once for each side,
   not a copy of it. Point the Change tests of this finding at the new side: until now they ran on the old side,
   red on purpose. Tests choose a side through the wiring, so add the control to the switch table now (step 4).
   Add an empty replacement class in its own file in the folder that holds new code (`NewSide/{{CONTROL}}.cs` in
   the sample). Run everything twice: once with every member throwing, once with every member returning a default
   (null, empty, false, zero). Red both times, and no failure is on the old side. A class that always throws passes
   a refusal case, and one that returns a default can pass a Change test by accident. So each Keep case on the new
   side must fail in at least one of the two runs, and each Change test of this finding in both. A test that does
   not is not testing anything: fix it first. Put both red counts in the commit message: the failed tests in each
   run, in total and by kind, counted again once step 3's tests are in. Do not commit the red state.
2. If part of the Change test waited for this phase (the commit message of the Change test says which), write it
   now against the empty class. Red.
3. Fail closed. When the new side cannot do its job (a secret or key that is missing, an error in a check, an input
   it does not know or cannot use), it refuses. It never falls back to the old side and never returns a default.
   Write a test for each case, with a legitimate call beside it that still gets through. A test the old side passes
   too is a `Keep_` test and runs on both sides; one that only the new side can be put through is a `Change_` test.
   Red: run both runs of step 1 again with these tests in; step 1's rules hold for them too. Then write the replacement
   until the Keep tests, the Change tests and these tests are green on the new side. Green.
4. Add the control to the switch table: one entry, one switch named for the control, read from configuration.
   Missing means the old side. A switch name or a value that is not understood stops the application, so a
   misspelled name cannot read as missing. Match names exactly, apart from letter case: a number is not a name. A
   mistyped prefix is the one thing this cannot catch: it reads as missing, so Phase 4 checks that the switch took.
   If there is no switch table yet, write that test first and watch it fail; if there is one, step 1 already added
   the entry. Either way, tests that go through every entry show that the entry exists, not that this control's
   factory reads it: add a test that sets only this control's switch and shows the factory builds the new side, and
   one that sets only another control's switch and shows it still builds the old side.
5. Add the guard, with its twin: a test that fails if the anti-pattern's shape turns up anywhere except the old side
   and the findings still as found (its allow-list: one list that the guards share, `Worklist.cs` in the sample).
   Only an anti-pattern with a shape the source shows (a banned call, a literal) gets such a rule. For the others
   the Change test is the guard, and it stays.
6. List what must exist outside the code before the switch can move: {{OUTSIDE_CHANGES}}, and what Phase 1 found
   missing, such as a caller. Do not make those changes.
7. Set the row's state in `findings.md` to "New side built, switch on the old side". It is "swapped" only when a
   person has moved the switch (Phase 4).

Done when: both sides pass the Keep tests, only the new side passes the Change test, the guard is green, the switch
still points at the old side, and the row in `findings.md` says so.
```

The new gate starts as no:

```csharp
public bool Allows(string? presentedKey) =>
    !string.IsNullOrEmpty(presentedKey)
    && CryptographicOperations.FixedTimeEquals(
        Encoding.UTF8.GetBytes(presentedKey), Encoding.UTF8.GetBytes(secrets.Get("webhook-key")));
```

The switch is where security work differs most from modernization. A missing switch means the old side, so nothing changes until someone decides. A name or a value nobody understands stops the application, so a misspelled name cannot pass for a missing switch and a typo cannot choose a side. The one thing it cannot see is a mistyped prefix: that reads as a missing switch, which is why Phase 4 runs the Change test after the move. And there is no fallback at run time: if the new side cannot read its secret, the call is refused. A fallback to the old side would be the weakness with extra steps.

#### What the run on the sample found

With the old code behind the seams and the nine new classes empty (every member throws), 31 of the 94 tests failed, every one of them on the new side. With the new side written, the whole suite is green: 94 of 94.

## Phase 4: swap, then retire

```text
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
```

Each control has its own switch, and the way back is the same switch. Signing needs one more thing: the other party has to accept both schemes during the window, which is why the scheme name travels with the request.

Retirement is part of the fix. The old side is deleted, the switch goes with it, and every secret the old side held is revoked. A secret that was in source stays exposed after it moves to a vault. Only revoking it closes the finding.

The sample enforces that. It keeps a fingerprint of every value that was ever in source, and the new side refuses a value on that list even when it arrives from the vault. A key that was moved and not replaced stops the call:

```csharp
if (KnownKeys.IsExposed(value))   // moved, not replaced: the value is still known outside the vault
    throw new InvalidOperationException($"'{name}' holds a value that was once in source. Replace it. Refusing to continue.");
```

#### What the run on the sample found

The sample stops before retirement on purpose, so both sides can be read next to each other. Its guard test allows credential-shaped literals in eleven files only: the nine files of the old side awaiting deletion, and the two worklist files. That list only ever gets shorter.

## Where the sample ended up

| Kind of test | Count | What it proves |
|---|---|---|
| Keep | 43 | Signing, the webhook, refunds, order reads, reset tokens, greetings, profile updates, error pages and the switches behave the same on both sides |
| Change | 18 | No key is refused, the signature is HMAC-SHA256, secrets come from the vault, a key that was once in source is refused, an error inside a check is a refusal, someone else gets nothing, a token carries at least 128 bits and no two are alike, a name never becomes markup, a caller cannot post itself into the admin role, the caller gets a reference and not the detail, and a switch name or value that is not understood stops the application |
| Weakness | 7 | The old side still has the weakness: a call with no key gets in, an error counts as a yes, a caller can read someone else's order, the same seed gives the same token, markup reaches the page, a caller can post itself into the admin role, the stack trace is shown. Each is deleted at retirement |
| As-found pins | 12 | The twelve anti-patterns still on the worklist |
| Guard | 14 | The interface rules hold (seams of at most two members, callers take seams and never a side, only the wiring names a side, every test says its kind), and three anti-patterns exist only where the worklist says. Each rule has a twin test that shows it objecting to a bad example |
| **Total** | **94** | |

## Using the pattern on your own application

#### What you need first

- A build that is clean and a test run you believe.
- A list of findings, from a scanner, a review or both.
- A place for secrets, and the people who own it.
- A named security contact for anything that looks like a live exposure.

#### How to run it

One finding, one branch, the phases in order, one pull request per phase. A person reviews every pull request, and a person with security responsibility reviews Phase 3 and Phase 4. The agent that runs the prompts has no production access. People change vaults, keys and settings.

#### What goes wrong

- **A Keep test pins the weakness.** If it asserts the old signature bytes, no replacement can pass it. Pin what the other party observes.
- **The switch falls back.** Any path from the new side to the old one at run time puts the weakness back.
- **The old side is never deleted.** Put the retirement in the same ticket as the swap.
- **The secret moves and is not revoked.** Moving it changes where it is stored. It does not change who has already seen it.
- **The code is someone else's.** Hand the finding to its owner through the security team. Do not patch code you do not maintain or deploy.
- **The finding is a setting, not code.** A vault without audit logs or a server that accepts an old TLS version follows the same phases. The test is a read-only check script, and the change goes through change control.
- **The details leak.** File and line locations of an open finding belong with the security team, not in a ticket anyone can read.

#### What you end up with

Each closed finding leaves three things behind: Keep tests that describe what the business relies on, a Change test that proves the weakness is gone, and a guard that fails if it comes back.

#### Get the code

The sample, the prompts and the findings list are in the repository: https://github.com/YOLOVibeCode/secops-remediation-pattern. Run `dotnet test`.

A security fix asks everyone to trust that nothing else changed. This pattern replaces that trust with tests, one finding at a time.
