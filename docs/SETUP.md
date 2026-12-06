# Local setup

Use Visual Studio Community 2022 with ASP.NET and web development, the .NET 9 SDK, SQL Server, SSMS, Node.js 24 and Git. In SSMS, confirm the server or instance name by connecting with Windows authentication and running `SELECT @@SERVERNAME;`.

From the repository root, set local configuration in PowerShell. Replace the server value with the instance confirmed in SSMS.

```powershell
$apiProject = 'src/StudentTeacher.API'
$schoolServer = 'YOUR_SQL_SERVER_INSTANCE'
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=$schoolServer;Database=StudentTeacherCodeFirstDB;Trusted_Connection=True;TrustServerCertificate=True;" --project $apiProject
$schoolKey = [byte[]]::new(32)
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($schoolKey)
dotnet user-secrets set "Jwt:SigningKey" ([Convert]::ToBase64String($schoolKey)) --project $apiProject
dotnet dev-certs https --trust
dotnet tool restore
dotnet restore
dotnet ef database update --project $apiProject --startup-project $apiProject
```

The tool manifest pins EF CLI 9.0.23. Review migration targets before applying changes to existing data.

For separate development:

```powershell
dotnet run --project src/StudentTeacher.API --launch-profile "API development"
```

Open a second terminal:

```powershell
Set-Location src/StudentTeacher.Web
Copy-Item .env.example .env.local
npm.cmd ci
npm.cmd run dev
```

Open http://localhost:5173. The API uses HTTPS on port 7194. See [IIS Express deployment](DEPLOYMENT.md) for integrated hosting.
