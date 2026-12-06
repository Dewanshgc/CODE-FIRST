# SQL Server database

```mermaid
erDiagram
    USERS ||--o{ ACADEMIC_RECORDS : creates
    USERS {
        int UserId PK
        nvarchar Name
        date DateOfBirth
        nvarchar Email
        nvarchar NormalizedEmail UK
        nvarchar PasswordHash
        nvarchar Role
        bit IsActive
        datetime2 CreatedAtUtc
        datetime2 UpdatedAtUtc
    }
    ACADEMIC_RECORDS {
        int AcademicRecordId PK
        nvarchar Title
        nvarchar Description
        nvarchar Subject
        nvarchar Status
        int CreatedByUserId FK
        datetime2 CreatedAtUtc
        datetime2 UpdatedAtUtc
        rowversion RowVersion
    }
```

| Table | Column details |
| --- | --- |
| Users | Identity PK. Name 100, email and normalized email 254, hash 512, role 7. IsActive defaults to true. UpdatedAtUtc is nullable. |
| AcademicRecords | Identity PK. Title 150, description 1000, subject 100, status 9. Description and UpdatedAtUtc are nullable. |

Users have a unique normalized email index. AcademicRecords have indexes on creator ID, status, title and subject. The foreign key has restrictive deletion. SQL check constraints limit role and status to their enum names. The normalized email is a derived lookup key for identity uniqueness. Designation is represented once, by Role. Creator details live on Users. The status and role domains are fixed, so they are represented by enums and SQL constraints. Search matches prefixes in title and subject so the SQL query can use the corresponding indexes.

Updates submit the latest RowVersion, and deletes submit it via If-Match. EF includes the original token in the mutation predicate. SQL Server generates the new token after a successful update. A stale predicate yields HTTP 409.

The initial application database contains empty tables. Both tables contain user-dependent data. For a future independent reference table, fixed IDs and immutable reference values can be configured with HasData in IEntityTypeConfiguration and included in a reviewed migration. Register demonstration accounts through the API, then create demonstration records through the Teacher UI.

## Read-only SQL examples

```sql
SELECT r.Title, r.Subject, u.Name AS Creator
FROM dbo.AcademicRecords AS r
INNER JOIN dbo.Users AS u ON u.UserId = r.CreatedByUserId;

SELECT u.Name
FROM dbo.Users AS u
WHERE EXISTS (
  SELECT 1 FROM dbo.AcademicRecords AS r
  WHERE r.CreatedByUserId = u.UserId AND r.Status = 'Published'
);
```

## Migration lifecycle

Entity and Fluent API changes are compared to the snapshot by EF. EF writes the migration and a new snapshot. Review the generated operations, test against an isolated database and apply using database update. EF records applied migrations in `__EFMigrationsHistory`.

Visual Studio Package Manager Console syntax with the API as startup project:

```powershell
Add-Migration InitialCreate -Project StudentTeacher.API -StartupProject StudentTeacher.API
Update-Database -Project StudentTeacher.API -StartupProject StudentTeacher.API
Get-Migration -Project StudentTeacher.API -StartupProject StudentTeacher.API
Remove-Migration -Project StudentTeacher.API -StartupProject StudentTeacher.API
```

CLI equivalents from the root:

```powershell
$apiProject = 'src/StudentTeacher.API'
dotnet ef migrations add InitialCreate --project $apiProject --startup-project $apiProject
dotnet ef database update --project $apiProject --startup-project $apiProject
dotnet ef migrations list --project $apiProject --startup-project $apiProject
dotnet ef migrations remove --project $apiProject --startup-project $apiProject
```

InitialCreate creates both tables. AddRecordSearchIndexes adds the title and subject indexes. After a model change use a new descriptive migration name such as AddAcademicRecordCategory. Use Remove-Migration only for the latest unapplied migration. Applied migration and destructive schema changes require explicit approval.
