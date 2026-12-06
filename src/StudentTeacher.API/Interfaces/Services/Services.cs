using StudentTeacher.API.DTOs.Requests;
using StudentTeacher.API.DTOs.Responses;
using StudentTeacher.API.Entities;

namespace StudentTeacher.API.Interfaces.Services;

public interface IAuthService
{
    Task<Profile> RegisterAsync(RegisterRequest request, CancellationToken ct);
    Task<Session> LoginAsync(LoginRequest request, CancellationToken ct);
    Task<Profile> ProfileAsync(int id, CancellationToken ct);
}

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) Issue(User user);
}

public interface IAcademicRecordService
{
    Task<RecordPage> ListAsync(RecordQuery query, CancellationToken ct);
    Task<AcademicRecordResponse> ReadAsync(int id, CancellationToken ct);
    Task<AcademicRecordResponse> CreateAsync(RecordRequest request, int creatorId, CancellationToken ct);
    Task<AcademicRecordResponse> UpdateAsync(int id, RecordRequest request, CancellationToken ct);
    Task DeleteAsync(int id, byte[] version, CancellationToken ct);
}