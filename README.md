# Campus Events Management System (CEMS)

Course Project #1 — server-rendered ASP.NET Core MVC application.

## Prerequisites

- .NET 10.x SDK

## Run from the solution folder

```cmd
dotnet build
dotnet test
dotnet run --project src/CampusEvents
```

If you want to use HTTPS run:

```cmd
dotnet dev-certs https --trust
```

once, from then on only this:

```cmd
dotnet run --project src/CampusEvents --launch-profile https
```

If dependency restore reports a vulnerability, inspect the package advisory. Update the affected direct dependency to a compatible patched version, then rebuild and retest.

```cmd
dotnet package update --vulnerable --project src/CampusEvents
```

Open the URL printed by the application and select Events.

## Current scope

The application serves Home, Privacy, and Events pages through MVC, with shared navigation, project-owned CSS, and a controller-provided event title. It also includes an xUnit test project.

## Lesson 01 verification

Verified on 2026-11-23.

| Scenario | Observed result |
| --- | --- |
| Build | Solution compiled with zero warnings and zero errors. |
| xUnit | One test discovered and passed: `Index_ReturnsViewWithExpectedTemporaryTitle`. |
| Home, Events, and Privacy | All three routes returned HTTP 200 and `text/html; charset=utf-8`. Each response contained the shared navigation links. |
| Events preview | The HTML contained Student Research Showcase and Student Center. The server log confirmed that the Events action supplied the title. |
| Project stylesheet | `/css/site.css` returned HTTP 200 and `text/css`. |
| Unknown action | `/Events/NoSuchAction` returned HTTP 404. |
| Browser checks | Keyboard navigation and narrow-viewport rendering still require a browser check. |

During verification the execution environment denied writes to the ASP.NET Core Data Protection key store. The app served the public pages and CSS successfully.

### SRS traceability

| Reference | Implementation and evidence | Status |
| --- | --- | --- |
| §3.1–3.2 | C# MVC and Razor solution, shared semantic layout, project CSS, xUnit controller test, and Git. Build and test results are recorded above. | Partial |
| §9.2 | `GET /Events` returned HTTP 200 and server-rendered HTML containing the title supplied by the controller. | Verified |

This records the SRS references cited in Lesson 01. The approved Lesson 00 SRS is needed to update its original matrix.
