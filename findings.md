| # | Class | As found in the sample | What must be true when it is fixed | State |
|---|---|---|---|---|
| AP01 | Secrets | Credentials written into source | No credential in source. A secret that cannot be read stops the call | New side built, switch on the old side |
| AP02 | Identity | A user name and password in a connection string | The application signs in with a managed identity | As found |
| AP03 | Deny by default | The webhook check starts as granted | A call with no key is refused | New side built, switch on the old side |
| AP04 | Server-held credentials | The supplier credential is handed to every terminal | Terminals call a server, and only the server holds the credential | As found |
| AP05 | Cryptography | SHA-1 over key plus body, used as a signature | The signature is HMAC-SHA256 | New side built, switch on the old side |
| AP06 | Card data | Card fields written to the log | Card fields are never logged or stored | As found |
| AP07 | Personal data | Contact details hard-coded, and sent to an outside service | Only approved fields leave. No real person appears in source | As found |
| AP08 | Injection | SQL and URL paths built by joining text | Values travel as parameters and encoded path segments | As found |
| AP09 | Logging | Whole payloads logged | Log lines carry named fields only | As found |
| AP10 | Fail closed | An error inside a check counts as a pass | An error inside a check is a refusal | New side built, switch on the old side |
| AP11 | Object-level authorization | Any caller can read any order by its id | An order is returned only to its owner | New side built, switch on the old side |
| AP12 | Password storage | Passwords hashed with a fast hash and no salt | Passwords are stored with a slow, salted password hash | As found |
| AP13 | Randomness | Reset tokens from a guessable generator | Tokens come from a cryptographic random source | New side built, switch on the old side |
| AP14 | Transport | Every server certificate is accepted | A certificate that does not validate ends the connection | As found |
| AP15 | Path traversal | File names taken straight from the request | A path outside the folder is refused | As found |
| AP16 | Server-side request forgery | The server fetches any address it is handed | Only listed hosts are fetched | As found |
| AP17 | Cross-site scripting | Customer text written into the page as markup | Text is encoded on output | New side built, switch on the old side |
| AP18 | Mass assignment | Every posted field is copied onto the account | The caller can set named fields only | New side built, switch on the old side |
| AP19 | Error handling | The caller is shown the exception and stack trace | The caller gets a reference id, and the detail goes to the log | New side built, switch on the old side |
| AP20 | Deserialization | The payload names the type to create | Only known message types are read | As found |
| AP21 | Known keys | A vendor's quick-start key, the same in every environment, and keys that were once in source still accepted | Each environment has its own key. A key that was ever exposed is refused | As found. The new side refuses keys that were in source |
