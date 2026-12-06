using StudentTeacher.API.Enums;

namespace StudentTeacher.API.Entities;

public sealed class User
{
    public int UserId { get; set; }
    public string Name { get; set; } = "";
    public DateOnly DateOfBirth { get; set; }
    public string Email { get; set; } = "";
    public string NormalizedEmail { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public Role Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public ICollection<AcademicRecord> AcademicRecords { get; } = new List<AcademicRecord>();
}