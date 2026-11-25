# CEMS recovery and incident response

## Outage and restore

1. Confirm the current artifact, startup health, external SQL Server identity, network reachability and `__EFMigrationsHistory`. Match the browser's generic error reference with restricted host logs. Check database permissions and schema compatibility using the least privilege needed.
2. Notify the designated host operator and DBA. Preserve sanitized UTC timestamps, trace identifiers and deployment records. Avoid schema or data changes while diagnosing an unknown fault.
3. If restoration is approved, the DBA chooses a protected backup and restores first to an isolated target. Confirm that Events, Categories, user roles, Registrations and migration history match the selected recovery point. Verify this copy with temporary restricted credentials before production recovery.
4. After the approved recovery, retest browse, sign-in, role boundaries and persistent Registration counts. Record data gaps and elapsed recovery time. The institution and DBA must approve RPO and RTO targets.

## Privilege and roster incident rehearsal

If an Administrator grants themselves Organizer membership and accesses a foreign roster, correlate the role-grant and roster-read events by actor ID, target IDs, UTC and trace identifiers. Preserve only necessary restricted audit metadata. The identity operator assesses whether the account is compromised, contains it, reviews related memberships and revokes affected sessions. The privacy owner assesses exposure and determines notification and retention under approved policy. The host operator coordinates credential and key rotation if warranted, verifies access boundaries after recovery, and records review findings and follow-up owners.
