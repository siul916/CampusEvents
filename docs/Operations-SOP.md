# CEMS deployment procedure

1. **Approve.** Record the change owner, reviewer, target, window, source commit and archive SHA-256. Confirm the [readiness controls](Production-Readiness.md) with their designated owners.
2. **Preflight.** Identify the target database and read its migration history. Verify the recovery point, protected connection settings, distinct runtime and migration identities, TLS, and persistent Data Protection key custody.
3. **Apply.** Use the approved migration identity and reviewed EF SQL script or bundle. Capture migration results and the resulting schema version. Promote the same verified Release artifact and start it in Production with protected host configuration.
4. **Verify.** Browse Events and Details, sign in with approved test identities, exercise authorized Organizer and Participant operations, verify Administrator boundaries and inspect sanitized logs. Record outcomes and trace references.
5. **Respond.** If startup, schema checks or smoke tests fail, halt promotion. Follow [recovery and incident response](Recovery-and-Incident-Response.md). Review schema compatibility before rolling back the application.

The development verification uses LocalDB. The approved deployment target and operators are pending.
