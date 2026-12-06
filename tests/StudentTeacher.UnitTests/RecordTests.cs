using Microsoft.EntityFrameworkCore;
using Moq;
using StudentTeacher.API.DTOs.Requests;
using StudentTeacher.API.DTOs.Responses;
using StudentTeacher.API.Entities;
using StudentTeacher.API.Enums;
using StudentTeacher.API.Exceptions;
using StudentTeacher.API.Interfaces.Repositories;
using StudentTeacher.API.Services;

namespace StudentTeacher.UnitTests;

public sealed class RecordTests
{
    private static readonly byte[] Version = new byte[8];
    private static readonly RecordRequest Input = new(" Algebra ", "Lesson notes", "Mathematics", RecordStatus.Draft, Version);
    private readonly Mock<IAcademicRecordRepository> repository = new();
    private AcademicRecordService Service => new(repository.Object, TimeProvider.System);

    [Fact]
    public async Task GetRecords_ValidRequest_ReturnsRecords()
    {
        var query = new RecordQuery();
        var result = new RecordPage([], 1, 10, 0, new Dictionary<string, int>());
        repository.Setup(repo => repo.ListAsync(query, default)).ReturnsAsync(result);
        Assert.Same(result, await Service.ListAsync(query, default));
        repository.Verify(repo => repo.ListAsync(query, default), Times.Once);
    }

    [Fact]
    public async Task GetRecord_UnknownId_ReturnsNotFound()
        => Assert.Equal(404, (await Assert.ThrowsAsync<ApiException>(() => Service.ReadAsync(7, default))).Status);

    [Fact]
    public async Task CreateRecord_ValidRequest_CreatesRecord()
    {
        var result = await Service.CreateAsync(Input, 8, default);
        Assert.Equal("Algebra", result.Title);
        Assert.Equal(8, result.CreatedByUserId);
        repository.Verify(repo => repo.AddAsync(It.Is<AcademicRecord>(record => record.CreatedByUserId == 8), default), Times.Once);
    }

    [Fact]
    public async Task CreateRecord_InvalidInput_RejectsRequest()
    {
        Assert.Equal(400, (await Assert.ThrowsAsync<ApiException>(() =>
            Service.CreateAsync(Input with { Title = " " }, 8, default))).Status);
        repository.Verify(repo => repo.AddAsync(It.IsAny<AcademicRecord>(), default), Times.Never);
    }

    [Fact]
    public async Task UpdateRecord_ValidRequest_UpdatesRecord()
    {
        var record = SetupRecord();
        var result = await Service.UpdateAsync(7, Input, default);
        Assert.Equal("Algebra", result.Title);
        Assert.NotNull(result.UpdatedAtUtc);
        repository.Verify(repo => repo.UpdateAsync(record, Version, default), Times.Once);
    }

    [Fact]
    public async Task UpdateRecord_UnknownId_ReturnsNotFound()
        => Assert.Equal(404, (await Assert.ThrowsAsync<ApiException>(() => Service.UpdateAsync(7, Input, default))).Status);

    [Fact]
    public async Task DeleteRecord_ExistingId_DeletesRecord()
    {
        var record = SetupRecord();
        await Service.DeleteAsync(7, Version, default);
        repository.Verify(repo => repo.DeleteAsync(record, Version, default), Times.Once);
    }

    [Fact]
    public async Task DeleteRecord_UnknownId_ReturnsNotFound()
        => Assert.Equal(404, (await Assert.ThrowsAsync<ApiException>(() => Service.DeleteAsync(7, Version, default))).Status);

    [Fact]
    public async Task RepositoryThrowsException_ServiceHandlesOrPropagatesCorrectly()
    {
        var error = new DbUpdateException();
        repository.Setup(repo => repo.AddAsync(It.IsAny<AcademicRecord>(), default)).ThrowsAsync(error);
        Assert.Same(error, await Assert.ThrowsAsync<DbUpdateException>(() => Service.CreateAsync(Input, 8, default)));
    }

    [Fact]
    public async Task UpdateRecord_ConcurrencyConflict_ReturnsConflict()
    {
        var record = SetupRecord();
        repository.Setup(repo => repo.UpdateAsync(record, Version, default)).ThrowsAsync(new DbUpdateConcurrencyException());
        Assert.Equal(409, (await Assert.ThrowsAsync<ApiException>(() => Service.UpdateAsync(7, Input, default))).Status);
    }

    private AcademicRecord SetupRecord()
    {
        var record = new AcademicRecord { AcademicRecordId = 7, RowVersion = Version };
        repository.Setup(repo => repo.FindAsync(7, default)).ReturnsAsync(record);
        return record;
    }
}