# IIS Express deployment

IIS Express is Visual Studio's local Windows web server. Full IIS is the independently managed Windows web server used for server deployments. This assignment uses IIS Express.

1. Configure SQL Server, the development signing key and HTTPS using [Setup](SETUP.md).
2. Run `npm.cmd ci` in `src/StudentTeacher.Web`. At the repository root run `powershell -File scripts/Build-Web.ps1`. The script builds React with the same-origin `/api` base URL and copies `dist` into the API project's `wwwroot`.
3. Open `StudentTeacher.CodeFirst.sln`. Set `StudentTeacher.API` as startup project. Select **IIS Express** and press F5 or Ctrl+F5. The checked-in profile requests HTTPS port 44375 and HTTP port 51230. Use the actual Visual Studio launch URL if the IDE assigns a different port.
4. At the HTTPS URL, confirm the login page, reload a React route, and verify `/api/nonexistent` returns a 404 ProblemDetails response. Swagger is under `/swagger` in Development.

The API maps controllers and an API-specific fallback before the SPA file fallback. The same origin serves React and API requests. The development CORS setting allows only the Vite origin for separate development.
If your PowerShell policy blocks script files, enter these commands at the workspace root:

```powershell
Push-Location src/StudentTeacher.Web
npm.cmd ci
$env:VITE_API_URL = '/api'
npm.cmd run build
Remove-Item Env:VITE_API_URL
Pop-Location
New-Item -ItemType Directory -Force src/StudentTeacher.API/wwwroot
Copy-Item src/StudentTeacher.Web/dist/* src/StudentTeacher.API/wwwroot -Recurse -Force
```
