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
