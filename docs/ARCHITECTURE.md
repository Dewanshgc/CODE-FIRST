# Architecture

```mermaid
flowchart LR
    React --> Axios
    Axios --> Controllers
    Controllers --> Services
    Services --> Repositories
    Repositories --> SchoolDbContext
    SchoolDbContext --> SQLServer["SQL Server"]
```

Controllers own HTTP routing and status mapping. Service interfaces provide a testable boundary for account and record rules. Repositories own EF queries, tracked changes, and SaveChangesAsync. Read responses project to DTOs through AsNoTracking. Route-level policies run before controller code. The JWT validation event checks that the account is still active and that its role still matches the token. Request cancellation flows through controllers, services and SQL operations.

The web app owns presentation, navigation, form feedback and session state. AuthProvider retains the token in memory. Axios attaches it and reports token failures to the provider. RoleProtectedRoute gates Teacher UI routes, while ASP.NET Core controls API permissions.

Academic records are shared across authenticated Students and Teachers. Status is descriptive. Any Teacher can manage a record. The API captures the original creator from the JWT.