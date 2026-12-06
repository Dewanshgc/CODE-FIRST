# Concepts and viva guide

| Concept | What and why | Where and how it participates |
| --- | --- | --- |
| C# classes and objects | A class defines state and operations. An object is a concrete instance. | AuthService.RegisterAsync creates a User object and sends it to the repository. |
| Interfaces | An interface describes behavior that several implementations can provide. | IUserRepository defines account access. AuthService uses it and Moq provides a substitute during tests. |
| Constructors | Constructors initialize instances and declare dependencies. | SchoolDbContext receives typed options so DI can configure SQL Server. |
| Encapsulation | Keep implementation details inside the owning type. | JwtTokenService.Issue uses private captured settings to sign a token and returns its public result. |
| Abstraction | Expose an operation at the level the caller needs. | IAcademicRecordService.ListAsync exposes paged records without making controllers handle EF queries. |
| Inheritance | Derive a specialized type from a base class. | SchoolDbContext derives from DbContext and overrides OnModelCreating. Controllers derive from ControllerBase. |
| Polymorphism | Call an interface and let its implementation decide how to perform the operation. | AuthService calls IUserRepository.FindByEmailAsync. Runtime uses SQL, and mock-based tests supply isolated results. |
| Dependency injection | A container resolves declared dependencies and controls their lifetime. | Program registers scoped repositories and services. ASP.NET constructs controllers per request. |
| Async and await | Await suspended I/O so the thread can handle other work. | UserRepository.FindAsync executes a cancellable EF query. Controllers await the result through the service. |
| LINQ | Language-integrated query operations shape filtering, projection and ordering. | AcademicRecordRepository.ListAsync builds a query with Where, OrderByDescending, Skip, Take and Select. |
| Entity Framework Core | A library that maps C# types and queries to database operations. | SchoolDbContext runs SQL Server queries and SaveChangesAsync. |
| ORM | An object-relational mapper bridges objects and tables. | EF maps AcademicRecord objects to rows using AcademicRecordConfiguration. |
| Entity models | Classes represent persisted business data and relationships. | User and AcademicRecord model the account and its created records. |
| DbContext | The EF session handles queries, tracking, and persistence. | SchoolDbContext is scoped to a request and used by the repositories. |
| DbSet | A DbSet exposes a query and mutation entry point for one entity type. | SchoolDbContext.AcademicRecords provides the record query root. |
| Code First and DB First | Code First evolves the schema from models. DB First generates models from a schema. | SchoolDbContextFactory and InitialCreate implement Code First for this assignment. |
| Migrations | A versioned set of schema changes applies differences between the models and the snapshot. | InitialCreate.Up creates the account and record tables. EF records it in migration history. |
| Data Annotations | Attributes describe validation and related metadata. | RegisterRequest uses Required, EmailAddress and StringLength. MVC checks inputs before the action runs. |
| Fluent API | Chained configuration calls describe detailed mapping rules. | UserConfiguration.Configure creates the unique normalized email index. |
| Change tracking | EF remembers loaded entity values and writes changes. | AcademicRecordRepository.FindAsync loads a tracked record for update or delete. |
| AsNoTracking | Read-only queries bypass the entity tracker. | AcademicRecordRepository.ReadAsync projects a response DTO without tracking changes. |
| Repository pattern | Repositories encapsulate storage-specific queries and writes. | UserRepository.AddAsync persists the account and maps a unique index failure to conflict. |
| Service layer | Services coordinate rules that belong to the application. | AcademicRecordService.UpdateAsync validates input and maps concurrency failures. |
| DTOs | Data-transfer objects define the fields that cross the API boundary. | Profile excludes PasswordHash and normalized email. RecordRequest excludes creator identity. |
| MVC and Web API | Controllers map HTTP requests to actions. Web API actions return data and status codes. | AcademicRecordsController.Create returns a 201 response and Location. React renders the view. |
| HTTP methods | HTTP verbs describe the intended operation. | AcademicRecordsController uses GET for reads, POST for creation, PUT for editing and DELETE for removal. |
| REST APIs | HTTP operations address resources through consistent URLs and representations. | Clients use /api/academic-records and /api/academic-records/{id}. |
| HTTP status codes | Codes summarize the outcome for clients. | Authorization returns 401 for missing credentials or 403 for an insufficient role. ApiExceptionHandler maps domain failures. |
| Middleware | Pipeline components inspect or act on requests and responses. | Program adds exception handling, CORS, rate limiting, authentication and authorization. |
| JWT authentication | A signed token identifies an account and expires after a short interval. | JwtTokenService.Issue signs it. JwtBearer validates it and looks up the active account. |
| Authorization | Authorization determines whether an identified account can perform an action. | RecordTeacher policy restricts POST, PUT and DELETE to Teacher. |
| React components | Components render composable units of UI. | Records passes record data into AcademicRecordTable and filter state into Pagination. |
| React hooks | Hooks attach state, effects and context to function components. | useResource loads data, handles feedback and cancels stale list requests. |
| Axios | An HTTP client wraps requests and supports interceptors. | api/client.js attaches Bearer credentials and clears the session on an authenticated 401. |
| xUnit | A .NET testing framework discovers and runs facts and theories. | RecordTests uses facts to validate the record service. |
| Moq | A mocking library supplies controlled behavior and verifies interactions. | AuthTests verifies that duplicate registration never calls AddAsync. |
| Arrange, Act, Assert | Structure tests around setup, an operation and its observable outcome. | UpdateRecord_ConcurrencyConflict_ReturnsConflict configures a failure, calls the service and checks 409. |
| Jest | A JavaScript test runner supports isolated execution and mocks. | App.test.jsx mocks the Axios boundary and checks login behavior. |
| React Testing Library | Queries rendered DOM similarly to how users find controls. | Table.test.jsx finds the edit link by accessible role and name. |
| Selenium | WebDriver automates real browser interactions. | SchoolWorkflowTests uses page objects to exercise login and CRUD through the host. |
| Regression testing | Repeat checks to find behavior broken by changes. | CI reruns tests and builds after pushes and pull requests. |
| IIS Express | A development web server embedded in Visual Studio workflows. | The launch profile hosts the API and the built React assets over local HTTPS. |

## Execution walkthroughs

1. **Registration.** Account collects form values. Axios posts to AuthController.Register. MVC validates the DTO and AuthService checks designation, date of birth and email. PasswordHasher hashes the password. UserRepository saves the user and a 201 returns the profile.
2. **Login.** AuthController.Login calls AuthService.LoginAsync. The service finds the normalized email, checks activity, verifies the hash and calls JwtTokenService.Issue. AuthProvider retains the returned session.
3. **JWT validation.** Axios adds the bearer token. JwtBearer checks signature, issuer, audience and expiry. Its event checks the active account and role. Authorization applies the endpoint policy before the controller runs.
4. **Teacher creation.** The form posts a record. The Teacher policy succeeds. The controller reads the creator ID from the principal, and the service assigns timestamps and calls the repository. SQL generates the ID and row version.
5. **Student creation attempt.** Authentication succeeds. The Teacher authorization policy rejects the Student principal with 403 before record service execution.
6. **Update.** The form loads the record version and submits it with its edited fields. The repository uses it as EF's original concurrency value. SQL generates a replacement on success. A stale version yields 409.
7. **Delete.** The UI confirms deletion and supplies the version in If-Match. EF checks it in the deletion statement. The API returns 204 and the list refreshes.
8. **Logout.** AuthProvider drops the token and account state and React navigates to login. Opening a protected page requires a new session. The existing token retains its original expiry.