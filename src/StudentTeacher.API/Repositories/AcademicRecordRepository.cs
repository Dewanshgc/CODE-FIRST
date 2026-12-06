using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using StudentTeacher.API.Data;
using StudentTeacher.API.DTOs.Requests;
using StudentTeacher.API.DTOs.Responses;
using StudentTeacher.API.Entities;
using StudentTeacher.API.Interfaces.Repositories;

namespace StudentTeacher.API.Repositories;

public sealed class AcademicRecordRepository(SchoolDbContext db) : IAcademicRecordRepository
{
    private static readonly Expression<Func<AcademicRecord, AcademicRecordResponse>> Projection = record =>
        new(record.AcademicRecordId, record.Title, record.Description, record.Subject, record.Status,
            record.CreatedByUserId, record.CreatedAtUtc, record.UpdatedAtUtc, record.RowVersion);

    public async Task<RecordPage> ListAsync(RecordQuery query, CancellationToken ct)
    {
        var records = db.AcademicRecords.AsNoTracking();
        var counts = await records.GroupBy(record => record.Status)
            .Select(group => new { Status = group.Key, Count = group.Count() }).ToListAsync(ct);
        var search = query.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
            records = records.Where(record => record.Title.StartsWith(search) || record.Subject.StartsWith(search));
        if (query.Status is { } status)
            records = records.Where(record => record.Status == status);
        var total = await records.CountAsync(ct);
        var items = await records.OrderByDescending(record => record.AcademicRecordId)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).Select(Projection).ToListAsync(ct);
        return new RecordPage(items, query.Page, query.PageSize, total,
            counts.ToDictionary(row => row.Status.ToString(), row => row.Count));
    }

    public Task<AcademicRecordResponse?> ReadAsync(int id, CancellationToken ct)
        => db.AcademicRecords.AsNoTracking().Where(record => record.AcademicRecordId == id)
            .Select(Projection).SingleOrDefaultAsync(ct);

    public Task<AcademicRecord?> FindAsync(int id, CancellationToken ct)
        => db.AcademicRecords.SingleOrDefaultAsync(record => record.AcademicRecordId == id, ct);

    public async Task AddAsync(AcademicRecord record, CancellationToken ct)
    {
        db.AcademicRecords.Add(record);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(AcademicRecord record, byte[] version, CancellationToken ct)
    {
        var entry = db.Entry(record);
        entry.Property(item => item.RowVersion).OriginalValue = version;
        entry.Property(item => item.UpdatedAtUtc).IsModified = true;
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(AcademicRecord record, byte[] version, CancellationToken ct)
    {
        db.Entry(record).Property(item => item.RowVersion).OriginalValue = version;
        db.AcademicRecords.Remove(record);
        await db.SaveChangesAsync(ct);
    }
}
