# CEMS requirements traceability

## Lesson 01

See the [Lesson 01 verification record](../README.md#lesson-01-verification) for the MVC baseline and SRS §3.1–3.2 and §9.2.

## Lesson 02

| Requirement | Implementation and observed evidence | Status |
| --- | --- | --- |
| UC-001 | Opened the public catalog and followed the Library Research Night link in the browser. Search, filtering, pagination, and registration availability remain. | Partial |
| FR-SRH-001 / BR-EVT-005 | The SQL Server catalog test passed. The Development browser displayed only Library Research Night and Career Networking Lunch, in that order. | Verified for this slice |
| FR-SRH-002 | The catalog integration test passed, including equal-start ordering by ID. | Verified for this slice |
| FR-SRH-003 | Library Research Night rendered its Details page. The Draft and unknown ID test verified the error view and HTTP 404. | Verified for this slice |
| FR-SRH-004 | Details rendered the category, location, schedule, organizer, and configured capacity. Remaining registration availability depends on registration data. | Partial |
| FR-SRH-008 | The current Details query accepts Published events. Direct access to previously published Cancelled events is deferred. | Deferred |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004 | LocalDB applied InitialCemsCatalog with the date and capacity checks and the required Category foreign key. | Verified in applied schema |
| BR-CAT-001 | Category-name uniqueness is deferred. | Deferred |
| BR-CAT-002 | The applied migration created the Event–Category foreign key with ON DELETE NO ACTION. | Verified in applied schema |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Development connection uses User Secrets. The controlled Details error passed automated verification. Keyboard and narrow-viewport checks are pending. | Partial |
| NFR-PER-001–002 | The catalog filters and sorts with a database query. Pagination remains pending. | Partial |
| AC-001 / AC-005 / AC-008–011 / AC-013 | Verified the LocalDB migration, catalog, first event Details page, and two SQL Server controller tests on Windows. | Partial |

### Observed verification

- SQL Server 2025 Express LocalDB applied `20261124005420_InitialCemsCatalog` successfully.
- `dotnet test --no-build` reported 2 passed, 0 failed, and 0 skipped in 10.2 seconds on Windows, against LocalDB.
- The complete Lesson 02 test assembly reported 5 passed, 0 failed, and 0 skipped in 11 seconds against LocalDB. The three development seed cases covered empty data, an existing unrelated event, and an existing seed event.
- Browser observations used the Development app at `http://localhost:5266`.

### Pending verification

- Verify keyboard focus, narrow-viewport rendering, and the empty catalog in a disposable Development database.

## Lesson 03

| Requirement | Implementation and observed evidence | Status |
| --- | --- | --- |
| UC-001 / FR-SRH-001 | The Events catalog combines title or location search and Category filtering with Published upcoming eligibility. Browser checks confirmed the Library search and Career filter. SQL Server tests passed for combined criteria and empty results. | Verified for this slice |
| FR-SRH-002 | SQL Server tests passed for stable start-time/ID ordering and page boundaries at 10, 25, and 50 results. | Verified for this slice |
| FR-SRH-003 | The existing Draft and unknown Event Details checks passed. | Verified for this slice |
| NFR-PER-001–002 | The filtered query counts matches and uses SQL Server pagination before materializing the result page. | Verified for this slice |

On 2026-11-24, `dotnet test --no-build` reported 20 passed, 0 failed, and 0 skipped in 47.0 seconds on Windows with LocalDB. Coverage included page normalization, invalid page sizes, and rendered HTTP error responses. A manual browser check of the final pager at narrow widths remains open.

## Lesson 04

- Applied `AddIdentityAuthentication` to the existing Development database on SQL Server Express LocalDB. The browser still displayed the two existing public Events after the upgrade.
- Verified registration, sign-in, access to Participant Area, and sign-out in the local browser. The Organizer and Administrator test accounts each displayed their assigned role after signing in.
- The Windows LocalDB test run reported 28 passed, 0 failed, and 0 skipped in 93 seconds. It included the inherited catalog checks and the authentication and authorization HTTP checks.
- Development credentials are stored in User Secrets. The manual legacy-email conflict scenario remains unverified.

## Lesson 05

On 2026-11-24, the Windows LocalDB run reported 39 passed, 0 failed, and 0 skipped in 145.7 seconds. The suite includes the 28 inherited cases and 11 Organizer workflow cases.

| Requirement | Implementation and observed evidence | Status |
| --- | --- | --- |
| UC-005 / FR-EVT-001–003 | Organizer Create persists a Draft under the authenticated user's ID. The HTTP test verified the saved values and ignored forged ownership and status. | Partial |
| FR-EVT-005 / BR-AUT-002 | Manage restricts access to Organizers and lists their own Events. The HTTP test exercised anonymous, Participant, and Organizer requests. | Verified for this slice |
| FR-EVT-004 / BR-EVT-001 / BR-EVT-003–004 | Five invalid Create cases verified rejection and absence of unintended inserts. | Verified for this slice |
| FR-EVT-006 / BR-AUT-004 | Edit allows owned Drafts. Tests covered approved-field updates and rejection of foreign, Published, and Cancelled Events. | Partial |

On the local Development site, signed in as Organizer, created a test Event and confirmed it appeared as Draft in Manage My Events. Edited its title and verified the updated title and Draft status after saving.

## Lesson 06

On 2026-11-24, the Windows LocalDB run reported 59 passed, 0 failed, and 0 skipped in 235.0 seconds.

| Requirement | Implementation and observed evidence | Status |
| --- | --- | --- |
| FR-EVT-010 / FR-SRH-008 / BR-EVT-007 | Published a future test Draft in the browser, observed it in the catalog, then cancelled it. Its direct Details link displayed the cancellation notice. The SQL Server regression also confirmed exclusion from the catalog after cancellation. | Verified for this slice |
| FR-EVT-004 / FR-EVT-006 / BR-EVT-009–010 | The tests verified Draft and Published edits, refused Cancelled edits, and preserved ownership and server-managed fields. Registration capacity constraints remain for the registration workflow. | Partial |
| BR-AUT-004 / NFR-SEC-003 | Lifecycle HTTP tests exercised Organizer authorization, foreign ownership and antiforgery. The deletion test confirmed that GET preserves a Draft and an authorized POST deletes the isolated test row. | Verified for this slice |

## Lesson 07

- Applied `AddParticipantRegistrations` to Windows SQL Server Express LocalDB. The migration created the Registration table, its restricted foreign keys, and the unique User/Event index.
- The first cumulative run discovered 72 cases. It reported 70 passed, 2 failed, and 0 skipped. The catalog alert was missing for an unavailable Draft; the other failure was a LocalDB timeout in temporary-database cleanup. After adding the alert, a targeted rerun reported 5 passed, including both previously failing cases.
- The final build compiled without warnings or errors. In the browser, registered for Library Research Night, saw the remaining count drop from 60 to 59, found the entry in My Registrations, cancelled it, and verified that capacity returned to 60.

| Requirement | Implementation and observed evidence | Status |
| --- | --- | --- |
| UC-003 / FR-REG-001–005 / BR-REG-001–004 | SQL Server service and HTTP tests covered successful insertion, duplicates, Draft refusal, and competing requests for the last seat. | Verified for this slice |
| UC-004 / FR-REG-006–008 / BR-REG-005–006 | The HTTP ownership check passed. Browser verification confirmed cancellation and recovery of the place. | Partial |
| FR-SRH-004 / FR-SRH-008 | Details shows the current and remaining counts from the database. Inherited public catalog and Cancelled Details tests are retained. | Verified for this slice |
| FR-EVT-011 / BR-EVT-008 / BR-EVT-009 | SQL Server HTTP cases passed for Draft deletion refusal with registrations and competing registration and capacity edits. | Verified for this slice |

## Lesson 08

On 2026-11-24, applied `EnforceCategoryNameUniqueness` to Development LocalDB. The migration checks existing names before narrowing the column and creating the case-insensitive unique index. The targeted SQL Server run reported 15 passed, 0 failed, and 0 skipped in 67.7 seconds.

| Workflow | Observed automated evidence |
| --- | --- |
| Organizer roster | Owned access, foreign denial, and the dual Organizer/Administrator exception passed. |
| Administrator oversight | Role protection, eligible cross-owner cancellation with stable ownership, invalid-state refusal and antiforgery checks passed. |
| Organizer membership | Grant and removal changed only the selected role membership. |
| Categories | Case-variant conflict, database uniqueness and protection of referenced Categories passed. |

The cumulative run and manual review of Administration navigation are tracked in Lesson 09.
