using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentTeacher.API.Entities;

namespace StudentTeacher.API.Data.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", table => table.HasCheckConstraint("CK_Users_Role", "[Role] IN ('Student','Teacher')"));
        builder.HasKey(user => user.UserId);
        builder.Property(user => user.Name).IsRequired().HasMaxLength(100);
        builder.Property(user => user.Email).IsRequired().HasMaxLength(254);
        builder.Property(user => user.NormalizedEmail).IsRequired().HasMaxLength(254);
        builder.Property(user => user.PasswordHash).IsRequired().HasMaxLength(512);
        builder.Property(user => user.Role).HasConversion<string>().HasMaxLength(7);
        builder.Property(user => user.IsActive).HasDefaultValue(true);
        builder.HasIndex(user => user.NormalizedEmail).IsUnique();
    }
}

public sealed class AcademicRecordConfiguration : IEntityTypeConfiguration<AcademicRecord>
{
    public void Configure(EntityTypeBuilder<AcademicRecord> builder)
    {
        builder.ToTable("AcademicRecords", table => table.HasCheckConstraint("CK_AcademicRecords_Status", "[Status] IN ('Draft','Published','Archived')"));
        builder.HasKey(record => record.AcademicRecordId);
        builder.Property(record => record.Title).IsRequired().HasMaxLength(150);
        builder.Property(record => record.Subject).IsRequired().HasMaxLength(100);
        builder.Property(record => record.Description).HasMaxLength(1000);
        builder.Property(record => record.Status).HasConversion<string>().HasMaxLength(9);
        builder.Property(record => record.RowVersion).IsRowVersion();
        builder.HasIndex(record => record.Status);
        builder.HasIndex(record => record.Title);
        builder.HasIndex(record => record.Subject);
        builder.HasOne(record => record.Creator).WithMany(user => user.AcademicRecords)
            .HasForeignKey(record => record.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
