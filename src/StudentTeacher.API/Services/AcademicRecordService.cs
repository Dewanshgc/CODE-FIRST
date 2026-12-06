using Microsoft.EntityFrameworkCore;
using StudentTeacher.API.DTOs.Requests;
using StudentTeacher.API.DTOs.Responses;
using StudentTeacher.API.Entities;
using StudentTeacher.API.Exceptions;
using StudentTeacher.API.Interfaces.Repositories;
using StudentTeacher.API.Interfaces.Services;

namespace StudentTeacher.API.Services;

public sealed class AcademicRecordService(IAcademicRecordRepository records, TimeProvider clock) : IAcademicRecordService
{
    public Task<RecordPage> ListAsync(RecordQuery query, CancellationToken ct) => records.ListAsync(query, ct);

    public async Task<AcademicRecordResponse> ReadAsync(int id, CancellationToken ct)
        => await records.ReadAsync(id, ct) ?? throw Missing();

    public async Task<AcademicRecordResponse> CreateAsync(RecordRequest request, int creatorId, CancellationToken ct)
    {
        var record = new AcademicRecord { CreatedByUserId = creatorId, CreatedAtUtc = clock.GetUtcNow().UtcDateTime };
        Apply(record, request);
        await records.AddAsync(record, ct);
        return Map(record);
    }

    public async Task<AcademicRecordResponse> UpdateAsync(int id, RecordRequest request, CancellationToken ct)
    {
        var version = RequireVersion(request.RowVersion);
        var record = await records.FindAsync(id, ct) ?? throw Missing();
        Apply(record, request);
        record.UpdatedAtUtc = clock.GetUtcNow().UtcDateTime;
        await SaveAsync(() => records.UpdateAsync(record, version, ct));
        return Map(record);
    }

    public async Task DeleteAsync(int id, byte[] version, CancellationToken ct)
    {
        RequireVersion(version);
        var record = await records.FindAsync(id, ct) ?? throw Missing();
        await SaveAsync(() => records.DeleteAsync(record, version, ct));
    }

    private static void Apply(AcademicRecord record, RecordRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Subject)
            || request.Status is not { } status || !Enum.IsDefined(status))
            throw new ApiException(400, "Title, subject and a valid status are required.");
        record.Title = request.Title.Trim();
        record.Subject = request.Subject.Trim();
        record.Description = request.Description?.Trim();
        record.Status = status;
    }

    private static byte[] RequireVersion(byte[]? version)
        => version is { Length: 8 } ? version : throw new ApiException(400, "A valid row version is required.");

    private static async Task SaveAsync(Func<Task> save)
    {
        try { await save(); }
        catch (DbUpdateConcurrencyException)
        {
            throw new ApiException(409, "This record changed. Reload it and retry.");
        }
    }

    private static AcademicRecordResponse Map(AcademicRecord record) => new(record.AcademicRecordId, record.Title,
        record.Description, record.Subject, record.Status, record.CreatedByUserId,
        record.CreatedAtUtc, record.UpdatedAtUtc, record.RowVersion);

    private static ApiException Missing() => new ApiException(404, "Academic record not found.");
}
