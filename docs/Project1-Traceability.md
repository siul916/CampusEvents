# Project 1 acceptance evidence

The [lesson history](traceability.md) records the observed checks for Lessons 01–08. Use this file to reconcile current acceptance with the approved SRS when it is available.

| Scope | Evidence and status |
| --- | --- |
| UC-001 / AC-001 | Local catalog verification and SQL Server search, filtering, pagination and Details regression cases. Instructor deployment verification remains pending. |
| UC-002 / AC-002 | Development registration, sign-in and role display. Isolated HTTP authentication, authorization and antiforgery cases. |
| UC-005 / AC-003 | Development created, edited, published and cancelled a Draft. SQL Server cases cover owner scoping and refusal. |
| UC-003–004 / AC-004–005 | Development registration and cancellation restored capacity. SQL Server checks cover duplicate, ownership and final-seat behavior. |
| UC-006–008 / AC-006–007 | Lesson 08 SQL Server tests cover roster scopes, administration, role membership, and category integrity. |
| AC-008–010 | 92 of 92 cumulative LocalDB cases passed. The suite verified request limits, generic error responses, migration-backed persistence, and both gated Edit/Publish orders. |
| AC-011 | Pending final cross-browser, accessibility and representative performance measurements. |
| AC-012 | Release handoff prepared locally. Instructor-approved deployment, host configuration and smoke checks remain pending. See [readiness controls](Production-Readiness.md). |
| AC-013 | Root README provides build, local SQL Server, tests and Release commands. |

## Final local verification

- Windows with SQL Server Express LocalDB. The final test report recorded 92 discovered, executed and passed, with zero failures or omissions.
- The Edit/Publish tests coordinated both operation orders through an EF command interceptor. Other forced lifecycle schedules and server-side lock observations remain pending.
- The NuGet audit reported no known vulnerable direct or transitive packages for either project from nuget.org.
- The Release build was published locally. The instructor-approved deployment and live smoke tests remain pending.
