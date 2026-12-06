# Student Teacher Management System

Student and Teacher accounts share a React workspace for browsing academic records. Teachers can create, edit, and delete records. The API enforces permissions and stores accounts and records in SQL Server.

## Stack and layout

- `src/StudentTeacher.API` contains the .NET 9 ASP.NET Core controllers, services, EF Core 9 SQL Server repositories, migrations, and IIS Express profile.
- `src/StudentTeacher.Web` contains React, JavaScript, React Router, Axios, Vite, and Jest with React Testing Library.
- `tests` contains xUnit and Moq service tests, WebApplicationFactory authorization tests, and C# Selenium browser scenarios.
- `docs` contains the setup, design, test, deployment, security, and viva materials.
- `.github/workflows/ci.yml` runs build and database-independent tests.

React → Axios → ASP.NET Core controllers → services → repositories → EF Core → SQL Server.

## Start locally

Install Visual Studio Community with the ASP.NET and web development workload, .NET 9 SDK, SQL Server and SSMS, Node.js with npm, and Git. Set the SQL Server instance and generate a signing key using [Setup](docs/SETUP.md), then apply `InitialCreate`. Open `StudentTeacher.CodeFirst.sln` in Visual Studio.

For separate development, run the API using its `API development` profile and run `npm.cmd run dev` in the web project with the development API URL in `.env.local`. For integrated deployment, run `powershell -File scripts/Build-Web.ps1` and select the IIS Express profile. Swagger is at `/swagger` in Development.

See [API and Postman](docs/API.md), [database and migrations](docs/DATABASE.md), [test commands and Selenium](docs/TESTING.md), and [IIS Express](docs/DEPLOYMENT.md). The [security notes](docs/SECURITY.md) explain local Teacher registration, in-memory JWT sessions and production limitations. Check [requirements traceability](docs/REQUIREMENTS_TRACEABILITY.md) for verification.

## Git workflow

`git status` inspects changes. `git branch` lists branches. `git switch -c feature/name` creates and switches to a branch. `git switch main` changes the checked-out branch, which `git checkout main` can also do. `git add <path>` stages changes and `git commit -m "Describe change"` checks those staged changes into the local history. `git pull` brings remote changes into the current branch and `git push` publishes local commits to a configured remote. A Git commit is local until pushed.