# CEMS production readiness

## Release decision

**Local release candidate only.** Deployment is blocked pending approval of the host, SQL Server endpoint, campus time zone, privacy policy, and operational owners. The instructor or designated operator must approve these details before promotion. LocalDB and classroom identities are for Windows Development and disposable tests.

| Control | Local behavior or evidence | Deployment decision owner |
| --- | --- | --- |
| OPS-ACCOUNT | Login and Register POSTs have independent limits of five submissions per minute per resolved remote IP. Rejection returns 429 and a retry interval. Identity account lockout remains disabled for failed password attempts. | Host operator to approve limits for campus NAT, trusted proxies, and any shared multi-instance enforcement. |
| OPS-HTTP-LOG | ASP.NET Core HTTP logging allows method, path, response status and duration. The local sink is the Development console. The test host captures only the HTTP middleware category. | Host operator to approve sink, access, retention, transport, and any sensitive identifiers in paths. |
| OPS-SQL | The application uses EF Core with a host-provided SQL Server connection. | DBA to provision distinct runtime and migration identities. Runtime needs application-data CRUD on the CEMS schema, while migrations use separately approved DDL permissions. |
| OPS-SECRETS | Development credentials use User Secrets. Production reads `ConnectionStrings__DefaultConnection` from protected configuration. | Host operator to approve secret store, rotation, access and revocation. |
| OPS-KEYS | The isolated test host uses ASP.NET Core Data Protection. Production key storage is host-dependent. | Host operator to provide protected persistent keys, application isolation and tested backup and rotation. |
| OPS-TIME | The current model uses local wall-clock Event timestamps. An explicit production zone and DST policy remain undecided. | Instructor or institution to approve the zone and policy before deployment. |
| OPS-RECOVERY | Recovery procedure is documented. Live backup and restore evidence is pending. | DBA and host operator to approve the backup window, RPO, RTO and rehearsal. |
| OPS-SUPPLY | Record the dependency audit and artifact digest with the release handoff. | Release maintainer to review the actual audit and approve promotion. |

## Data exposure and security events

| Data | Access and purpose | Exposure and retention decision |
| --- | --- | --- |
| Account names and emails | Account holder for sign-in and identity, authorized role administrators for membership, and an Organizer for an owned roster. A user with both Organizer and Administrator can read foreign rosters. | Identity tables, authorized browser views and protected backups. Institution privacy owner to define retention and evidence-redaction policy. |
| Organizer membership and Event ownership IDs | Server authorization and administrative oversight. | Restricted operational logs may record stable IDs. Access and retention require operator approval. |
| Registration association and timestamp | Participant for own records and authorized roster viewers. Counts appear on public Event Details. | SQL Server and protected backups. Institution privacy owner to define retention. |
| Privileged actions | Organizer role grant/removal, Administrator Event cancellation and permitted foreign-roster reads record UTC, action, actor ID, target ID, outcome and trace ID. | Operator to approve audit access, retention and protection. Security events omit credentials and roster contents. |
| Backups and diagnostics | Designated operators for recovery and verification. | DBA and privacy owner to approve encryption, storage, access and disposal. |

See the [deployment procedure](Operations-SOP.md) and [recovery and incident response](Recovery-and-Incident-Response.md).
