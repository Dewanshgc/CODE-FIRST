# PH-06 delivery report

## Repository and architecture

```text
StudentTeacher.CodeFirst.sln
src/
  StudentTeacher.API/  Controllers, DTOs, services, repositories, EF configuration, migrations
  StudentTeacher.Web/ React, Axios, routing, pages, styles, Jest tests and npm lockfile
tests/
  StudentTeacher.UnitTests/
  StudentTeacher.IntegrationTests/
  StudentTeacher.SeleniumTests/
docs/                  Setup, deployment, API, database, security, concepts, testing and traceability
scripts/               React-to-wwwroot build helper
.config/               Pinned EF CLI manifest
.github/workflows/     Restore, build, backend tests, Jest and web bundle
```

React calls ASP.NET Core controllers via Axios. Services apply account and academic rules. Repositories use EF Core query projection and change tracking against SQL Server. The combined site serves the React bundle and protected API from the same IIS Express origin.

| Layer | Versions and purpose |
| --- | --- |
| Runtime and development | .NET SDK 9.0.321, ASP.NET Core runtime 9.0.23, Visual Studio Community 2022 17.14.37906.3, IIS Express, SQL Server 17.0.1155.3, Node.js 24.18.0, npm 11.16.0, Git 2.56.1 |
| Backend | EF Core SQL Server, Design, Tools and EF CLI 9.0.23 for data access and migrations. JWT Bearer 9.0.23 for authentication. Swashbuckle 7.3.1 for Swagger |
| Frontend | React and React DOM 19.2.1, React Router DOM 7.10.1 for routes, Axios 1.13.2 for HTTP, Vite 7.2.6 and React plugin 5.1.1 for bundling |
| .NET tests | xUnit 2.9.2 and VS runner 2.8.2, Test SDK 17.12.0, Moq 4.20.72, WebApplicationFactory 9.0.23 and Selenium WebDriver/Support 4.38.0 |
| Frontend tests | Jest, babel-jest and jsdom environment 30.2.0, Babel packages 7.28.5, React Testing Library 16.3.0, jest-dom 6.9.1 and user-event 14.6.1 |

SQL Server has two related tables. Users have normalized unique email, a password hash, and a fixed role. AcademicRecords reference the creator with restrictive deletion and carry a SQL Server rowversion. Status, title and subject have indexes. The SQL Server migration history contains `20261206135415_InitialCreate` for the two tables and constraints and `20261206135742_AddRecordSearchIndexes` for the search indexes. EF generated designer files and a model snapshot.

## API and role permissions

| Method | Route | Anonymous | Student | Teacher |
| --- | --- | --- | --- | --- |
| POST | /api/auth/register | Allowed | Allowed | Allowed |
| POST | /api/auth/login | Allowed | Allowed | Allowed |
| GET | /api/auth/me | 401 | Own account | Own account |
| GET | /api/academic-records | 401 | List | List |
| GET | /api/academic-records/{id} | 401 | Read | Read |
| POST | /api/academic-records | 401 | 403 | Create |
| PUT | /api/academic-records/{id} | 401 | 403 | Update |
| DELETE | /api/academic-records/{id} | 401 | 403 | Delete |

## Verification

| Command or environment | Observed result |
| --- | --- |
| `dotnet tool restore` and `dotnet restore StudentTeacher.CodeFirst.sln` | Pinned EF tool and NuGet dependencies restored |
| `dotnet build StudentTeacher.CodeFirst.sln --no-restore` | Build succeeded with zero warnings and errors |
| `dotnet test tests/StudentTeacher.UnitTests --no-build --no-restore` | 15 passed |
| `dotnet test tests/StudentTeacher.IntegrationTests --no-build --no-restore` | 8 passed using actual ASP.NET Core authorization |
| `npm.cmd ci`, `npm.cmd test`, `npm.cmd run test:coverage`, `npm.cmd run build` | Clean install, 12 Jest tests, coverage report, production bundle |
| `dotnet ef database update` and `dotnet ef migrations has-pending-model-changes` | Applied Code First migrations and checked the snapshot |
| IIS Express at `https://localhost:44375` | React route and Swagger returned 200, unknown API returned 404, anonymous collection returned 401, and the OpenAPI document defined the Bearer scheme |
| `dotnet test tests/StudentTeacher.SeleniumTests --no-build --no-restore` | 5 passed with Chrome against the isolated IIS Express and SQL Server deployment |

The [traceability matrix](REQUIREMENTS_TRACEABILITY.md) has 29 rows. **28 of 29, or 96.6%,** have verification evidence. Hosted GitHub Actions is the remaining unverified row. Newman 6.2.1 imported both Postman artifacts and passed all eight HTTP assertions against the isolated SQL Server database. The isolated browser suite ran on a workspace-local IIS Express test host. Visual Studio Community also launched IIS Express using its generated configuration and served the login page and Swagger at the project profile HTTPS URL.

## Launch

On this workstation the main database and project's .NET User Secrets are configured. Visual Studio started the site at https://localhost:44375. To restart it, open `StudentTeacher.CodeFirst.sln` in Visual Studio Community, select `StudentTeacher.API` as the startup project, then select **IIS Express** and press Ctrl+F5. Open `https://localhost:44375`. The React build is already copied into the API project's local `wwwroot`. Register a local Student or Teacher account through the sign-in screen.

To rebuild the web assets, run the PowerShell commands in [IIS Express deployment](DEPLOYMENT.md). To configure another workstation, follow [Setup](SETUP.md). Keep the E2E host mapped to the separate `StudentTeacherCodeFirstDB_E2E` catalog before running [browser tests](TESTING.md).

## Decisions and limitations

- Records are shared across roles, and every Teacher can edit them. The original creator stays attached to the record. Search uses a status filter and case behavior follows the SQL Server collation. Title and subject search matches prefixes.
- Delete uses a quoted row version in If-Match. Updates use a row version field. On a conflict, reload the record or list before retrying.
- JWTs are kept in browser memory, so refreshing signs the user out. Logout clears the browser state. An issued token has its original lifetime and remains valid while the account stays active with the same role.
- Teacher self-registration is enabled in Development for the assignment. Production defaults to disabled. See the [security notes](SECURITY.md) for production limitations.
- Both tables require account-dependent data, so demonstration rows come from the registration and record endpoints instead of a data migration.
- Sandbox restrictions initially affected dependency restore, Windows-authenticated SQL, and the Windows Event Log provider in the test host. Package restore and SQL verification succeeded with authorization. The isolated integration host clears its logging providers. The workstation blocks PowerShell script files, so the deployment instructions include equivalent interactive commands.
- The CI workflow runs on GitHub pushes and pull requests. Hosted run results are recorded in the traceability matrix.
