using StudentTeacher.API.Enums;

namespace StudentTeacher.API.DTOs.Responses;

public sealed record Profile(int UserId, string Name, DateOnly DateOfBirth, string Email, Role Role);
public sealed record Session(string AccessToken, DateTime ExpiresAtUtc, Profile User);
public sealed record AcademicRecordResponse(int AcademicRecordId, string Title, string? Description,
    string Subject, RecordStatus Status, int CreatedByUserId, DateTime CreatedAtUtc, DateTime? UpdatedAtUtc, byte[] RowVersion);
public sealed record RecordPage(IReadOnlyList<AcademicRecordResponse> Items, int Page, int PageSize, int Total,
    IReadOnlyDictionary<string, int> StatusCounts);