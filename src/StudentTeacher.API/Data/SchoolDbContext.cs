using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using StudentTeacher.API.Entities;

namespace StudentTeacher.API.Data;

public sealed class SchoolDbContext(DbContextOptions<SchoolDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<AcademicRecord> AcademicRecords => Set<AcademicRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchoolDbContext).Assembly);
}

public sealed class SchoolDbContextFactory : IDesignTimeDbContextFactory<SchoolDbContext>
{
    public SchoolDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"), optional: true)
            .AddUserSecrets<SchoolDbContextFactory>(optional: true)
            .AddEnvironmentVariables().Build();
        return new SchoolDbContext(new DbContextOptionsBuilder<SchoolDbContext>()
            .UseSqlServer(config.GetConnectionString("DefaultConnection") ??
                "Server=YOUR_SQL_SERVER_INSTANCE;Database=StudentTeacherCodeFirstDB;Trusted_Connection=True;TrustServerCertificate=True;")
            .Options);
    }
}