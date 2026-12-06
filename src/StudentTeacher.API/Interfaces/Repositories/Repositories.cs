using StudentTeacher.API.DTOs.Requests;
using StudentTeacher.API.DTOs.Responses;
using StudentTeacher.API.Entities;

namespace StudentTeacher.API.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken ct);
    Task<User?> FindAsync(int id, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
}

public interface IAcademicRecordRepository
{
    Task<RecordPage> ListAsync(RecordQuery query, CancellationToken ct);
    Task<AcademicRecordResponse?> ReadAsync(int id, CancellationToken ct);
    Task<AcademicRecord?> FindAsync(int id, CancellationToken ct);
    Task AddAsync(AcademicRecord record, CancellationToken ct);
    Task UpdateAsync(AcademicRecord record, byte[] version, CancellationToken ct);
    Task DeleteAsync(AcademicRecord record, byte[] version, CancellationToken ct);
}