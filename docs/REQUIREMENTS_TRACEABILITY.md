# Requirements traceability

The IDs follow the numbered assignment sections. Related requirements share a row when they use the same implementation and verification. The [delivery report](DELIVERY.md) records the commands and distinguishes local verification from hosted or manual checks.

| ID | Requirement | Implementation and entry point | Coverage or evidence | Status and limitation |
| --- | --- | --- | --- | --- |
| PH06-01 | Complete local Student Teacher Management System | `StudentTeacher.CodeFirst.sln`, API `Program`, React `App` | .NET and Vite builds, IIS Express, Selenium | Implemented and verified |
| PH06-02 | Required runtime, framework, database, IDE and test stack; supporting package pins | API and test `.csproj`, web `package.json`, `package-lock.json`, tool manifest | Restore and build, installed Visual Studio Community and IIS Express inspected | Implemented and verified |
| PH06-03 | Student and Teacher registration, login, dashboards, record access, profiles, logout; 401 and 403 enforcement | `AuthController`, `AcademicRecordsController`, `Policies`, React `App`, `AuthProvider` | `AuthorizationTests`, `App.test.jsx`, `SchoolWorkflowTests` | Implemented and verified |
| PH06-04 | Layered API and React application, focused interfaces, DI, async cancellation and nullable references | `Program`, `Interfaces`, `Controllers`, `Services`, `Repositories`, web `src` | Source review and successful build | Implemented and verified |
| PH06-05 | Code First entities, primary/foreign keys, restrictive relationship, enums and constraints, unique normalized email, UTC columns, indexes and row version | `User`, `AcademicRecord`, `UserConfiguration.Configure`, `AcademicRecordConfiguration.Configure` | Generated migrations, applied SQL Server, CRUD browser test | Implemented and verified |
| PH06-06 | Context, SQL Server provider, design-time factory, config and generated migrations, snapshot and migration instructions | `SchoolDbContext`, `SchoolDbContextFactory`, `Migrations`, `DATABASE.md`, `SETUP.md` | EF update and model consistency check | Implemented and verified. Demonstration accounts and records are created through the API because both tables depend on an account |
| PH06-07 | Request validation, password hashing, duplicate/disabled handling, JWT signing and checks, Teacher registration switch and logout | `RegisterRequest`, `AuthService`, `JwtTokenService.Issue`, `UserRepository`, `Program`, `AuthProvider` | `AuthTests`, `AuthorizationTests`, `SchoolWorkflowTests` | Implemented and verified |
| PH06-08 | Eight REST endpoints, paging/search, projections, ProblemDetails, status codes, concurrency and overposting protection | Both controllers, `RecordQuery`, `AcademicRecordRepository`, `ApiExceptionHandler` | `RecordTests`, `AuthorizationTests`, IIS Express smoke and Selenium | Implemented and verified |
| PH06-09 | Focused service and repository interfaces, DI and structured logging | Five interfaces under `Interfaces`, concrete implementations under `Services`, `Authentication`, `Repositories` | Service unit tests and application-host verification | Implemented and verified |
| PH06-10 | Ten pages, reusable accessible controls, responsive CSS, Teacher counts and Student read-only UI | Web `App.jsx`, `pages`, `layouts`, `components`, `routes`, `styles/base.css` | Jest render and guard checks, Selenium workflows, Vite production build | Implemented and verified |
| PH06-11 | Axios base URL, authorization interceptor, error feedback and in-memory JWT | `api/client.js`, `utils/errors.js`, `AuthContext.jsx`, `main.jsx` | Jest and Selenium | Implemented and verified |
| PH06-12 | Fifteen xUnit/Moq backend unit cases | `AuthTests`, `RecordTests` | 15 passed | Implemented and verified |
| PH06-13 | Authorization integration via real middleware with isolated dependencies | `ApiFactory`, `AuthorizationTests` | 8 passed | Implemented and verified |
| PH06-14 | Jest, React Testing Library, Babel, Axios-boundary mocks, login/table/route and coverage scripts | `jest.config.cjs`, `babel.config.cjs`, `src/__tests__`, `package.json` | 12 passed, coverage command executed | Implemented and verified |
| PH06-15 | C# Selenium, five workflows, isolated catalog, page objects, failure screenshots and offline setup | `SchoolWorkflowTests`, `BrowserScenario`, `BrowserDriver`, `BrowserSettings`, `TESTING.md` | Browser results in delivery report | Implemented and verified |
| PH06-16a | Swagger Bearer support and walkthrough | API `Program`, `API.md` | Swagger served on IIS Express, JWT independently exercised | Implemented and verified |
| PH06-16b | Postman collection and environment | `StudentTeacher.postman_collection.json`, `Local.postman_environment.json` | Newman 6.2.1 loaded both artifacts and passed eight endpoint assertions against isolated IIS Express and SQL Server | Implemented and verified |
| PH06-17a | IIS Express HTTPS, same-origin app, API and SPA fallbacks, static bundle and SQL Server | `launchSettings.json`, `Program`, `Build-Web.ps1`, `DEPLOYMENT.md` | Published app served by IIS Express on port 44375, smoke and Selenium | Implemented and verified |
| PH06-17b | Visual Studio launch | `Properties/launchSettings.json`, `DEPLOYMENT.md` | Visual Studio launched IIS Express using its generated config. Login and Swagger returned HTTP 200 | Implemented and verified |
| PH06-18a | Local Git, ignore rules, setup artifacts and source control guidance | Root `.gitignore`, `README.md`, Git initialization | Git status and tracked-material review | Implemented and verified |
| PH06-18b | GitHub Actions restore, build and check workflow | `.github/workflows/ci.yml` | Corresponding local checks | Implemented but not verified. Hosted CI remains unexecuted in the local repository |
| PH06-19 | Assignment security controls and limitations | `SECURITY.md`, `Program`, `AuthService`, DTOs and repositories | Unit, authorization integration and Selenium evidence | Implemented and verified |
| PH06-20 | README, nine topic docs, ERD, queries, viva concepts and workflows | Root `README.md`, `docs` | File and content review | Implemented and verified |
| PH06-21 | Implement across backend, web, test, migration and deployment phases | Solution and complete repository layout | Build, migration, tests and IIS Express verification | Implemented and verified |
| PH06-22 | Detect tools and pin versions; use approved local setup | `.config/dotnet-tools.json`, project files, npm lockfile, `SETUP.md` | SDK, node, npm, Git, SQL and IIS Express checks | Implemented and verified |
| PH06-23 | Execute available builds/tests and migration against configured SQL Server | `TESTING.md`, `DELIVERY.md` | Recorded validation commands and outcomes | Implemented and verified |
| PH06-24 | Requirement mapping and transparent verification | This document | File and content review | Implemented and verified |
| PH06-25 | Final functional acceptance | Solution and commands in `DELIVERY.md` | Test suites, builds, migrations and IIS Express verification | Implemented and verified |
| PH06-26 | Structured final delivery report | `DELIVERY.md` | Report checked against implementation and observed outcomes | Implemented and verified |

Verification score is calculated per row. A local check verifies the behavior described in that row. Hosted or IDE-specific checks retain their own rows.
