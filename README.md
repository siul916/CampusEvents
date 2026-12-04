# Campus Events Management System (CEMS)

Course Project #1. CEMS is an ASP.NET Core MVC application for browsing campus Events, reserving places, and administering Events and Categories.

Deployment status: awaiting a verified public Azure URL. See [Azure deployment](#azure-deployment).

## Repository layout

- `src/CampusEvents` contains the C# application, Razor Views, project CSS, Identity configuration and EF Core migrations.
- `tests/CampusEvents.Tests` contains the xUnit HTTP and SQL Server regression tests.
- [RTM.MD](RTM.MD) maps the capstone use cases and acceptance IDs to implementation and evidence.
- `docs` contains [lesson evidence](docs/traceability.md), [acceptance evidence](docs/Project1-Traceability.md), [production readiness](docs/Production-Readiness.md), the [deployment procedure](docs/Operations-SOP.md), and [recovery and incident response](docs/Recovery-and-Incident-Response.md).

## Run locally

Install the .NET 10 SDK and use SQL Server Express LocalDB on Windows or an instructor-approved SQL Server endpoint. Clone the final lesson and run from the folder containing `CampusEvents.slnx`.

```powershell
git clone --branch lesson-09 https://github.com/siul916/CampusEvents.git
cd CampusEvents
dotnet restore
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Trusted_Connection=True' --project src/CampusEvents
```

The example connection is for Windows Development. Configure the four Development secret keys through .NET User Secrets. Choose distinct test emails and distinct passwords.

| Secret key | Local value |
| --- | --- |
| `SeedAccounts:Organizer:Email` | Organizer test email |
| `SeedAccounts:Organizer:Password` | Organizer test password |
| `SeedAccounts:Administrator:Email` | Administrator test email |
| `SeedAccounts:Administrator:Password` | Administrator test password |

Each password requires at least eight characters, uppercase, lowercase and a digit. Keep values in User Secrets outside Git. The Development initializer retains the original sample Organizer ID and seeds the classroom catalog once.

```powershell
dotnet ef database update --project src/CampusEvents --startup-project src/CampusEvents -- --environment Development
dotnet run --project src/CampusEvents
```

Open the localhost address printed in the terminal. To use the HTTPS profile, trust the local development certificate with `dotnet dev-certs https --trust` and add `--launch-profile https` to the run command.

## Use the application

- Visitors browse upcoming published Events, search by title or location, select a Category and page through results.
- Authenticated participants register for eligible Events and manage their current Registrations.
- Organizers manage their own Events and read their own attendance lists.
- Administrators oversee Events, manage Organizer membership, and maintain Categories. Foreign roster access requires both Organizer and Administrator.

## Verify and publish

```powershell
dotnet build
dotnet test --no-build
dotnet list CampusEvents.slnx package --include-transitive --vulnerable
dotnet publish src/CampusEvents/CampusEvents.csproj -c Release -o artifacts/CampusEvents-Release
```

Tests use a separate GUID-named migrated database per case and default to Windows LocalDB. On an approved alternate test SQL Server, use `CEMS_TEST_SQLSERVER` with a connection to `master` and authorized temporary-database permissions. Never point the fixture at a production server. Stop the Development app before rebuilding if Windows reports that the executable is in use.

Use the [deployment procedure](docs/Operations-SOP.md) for an approved host. Production needs protected configuration, a reviewed SQL Server migration and separate runtime/migration identities. The institution must approve the Event time zone and DST policy before deployment.

## GitHub Actions

[CEMS CI](.github/workflows/ci.yml) restores, builds and runs xUnit on a hosted Windows runner with isolated LocalDB databases. Each successful run uploads the tested Release package. Open the [Actions tab](https://github.com/siul916/CampusEvents/actions) to view the run, test results and artifact.

## Azure deployment

1. Verify the subscription and the `simplemdb` App Service plan in Azure. The inspected app used Linux Free F1 and the default static website container. Copy the default HTTPS domain from Overview. Confirm that the SQL database and its usage policy meet the deployment budget.
2. Review the target schema and apply the EF Core migration script or bundle using an approved migration identity. Set `ConnectionStrings__DefaultConnection` in protected App Service settings for a separate runtime identity. Arrange approved demo users and events. Automatic catalog and test-account seeding runs only in Development.
3. Configure GitHub's `production` environment and federated Azure OIDC identity for this repository. Limit its Azure deployment access to `simplemdb`. Set environment variables `AZURE_WEBAPP_NAME`, `AZURE_WEBAPP_URL`, `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, and `AZURE_SUBSCRIPTION_ID`. Configure the App Service container port as `8080` (`WEBSITES_PORT` for the classic container configuration). Keep database credentials in Azure's protected settings.
4. Once the workflow is on the repository's default branch, run [CEMS CD (Azure)](.github/workflows/cd.yml) manually for `lesson-09`. The first run can select `publish_image_only` to prepare the GitHub Container Registry package. After approval, make the image package publicly readable so Azure can pull it without registry credentials. The image contains the published app and loads configuration at runtime. A full release runs CI for the selected commit, publishes its Release image, deploys that image by digest, and checks the public Events catalog.
5. Verify the deployed use cases UC-001 through UC-008 and add the confirmed public HTTPS URL at the top of this README. See the [deployment procedure](docs/Operations-SOP.md) for operational checks and recovery.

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
