using StudentTeacher.API.Enums;

namespace StudentTeacher.API.Entities;

public sealed class AcademicRecord
{
    public int AcademicRecordId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public string Subject { get; set; } = "";
    public RecordStatus Status { get; set; }
    public int CreatedByUserId { get; set; }
    public User Creator { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];
}