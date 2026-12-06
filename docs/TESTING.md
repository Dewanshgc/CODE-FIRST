# Testing

From the repository root after restoring packages:

```powershell
dotnet build StudentTeacher.CodeFirst.sln
dotnet test tests/StudentTeacher.UnitTests --no-build
dotnet test tests/StudentTeacher.IntegrationTests --no-build
Push-Location src/StudentTeacher.Web
npm.cmd ci
npm.cmd test
npm.cmd run test:coverage
npm.cmd run build
Pop-Location
```

xUnit and Moq isolate service tests from EF and SQL Server. WebApplicationFactory exercises JWT and authorization middleware with isolated account and record dependencies. Calling controller methods directly bypasses middleware and automatic validation. CI builds Selenium and runs the other automated tests without an external database.

## Selenium with an isolated database

Use a dedicated local host with the combined application and SQL Server running. Use a separate terminal for test setup. Configure your confirmed SQL Server instance and use the dedicated E2E database:

```powershell
$schoolE2EServer = 'YOUR_SQL_SERVER_INSTANCE'
$env:ConnectionStrings__DefaultConnection = "Server=$schoolE2EServer;Database=StudentTeacherCodeFirstDB_E2E;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet ef database update --project src/StudentTeacher.API --startup-project src/StudentTeacher.API
```

Use the same connection override in the IIS Express process. Start Visual Studio from the configured shell or add the override to your local machine configuration. Confirm the host points to the E2E catalog in SQL Server before running:

```powershell
$env:SCHOOL_E2E_DATABASE = 'StudentTeacherCodeFirstDB_E2E'
$env:SCHOOL_E2E_URL = 'https://localhost:44375'
dotnet test tests/StudentTeacher.SeleniumTests --no-build
```

Selenium starts Chrome headless by default. Set `SCHOOL_E2E_HEADLESS=false` to watch interactively. Selenium Manager locates or acquires ChromeDriver. For an offline environment, obtain the ChromeDriver matching the installed browser through an approved channel and set `SCHOOL_E2E_DRIVER_DIR` to the directory containing chromedriver.exe. Screenshots are written to the test output's `screenshots` directory on failure. Accounts and the Student visibility fixture are unique and can remain in the isolated catalog. Confirm resource identity before any manual cleanup.