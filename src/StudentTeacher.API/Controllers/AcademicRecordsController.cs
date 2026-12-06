using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentTeacher.API.Authorization;
using StudentTeacher.API.DTOs.Requests;
using StudentTeacher.API.DTOs.Responses;
using StudentTeacher.API.Exceptions;
using StudentTeacher.API.Interfaces.Services;

namespace StudentTeacher.API.Controllers;

[ApiController, Route("api/academic-records"), Authorize(Policy = Policies.Reader)]
public sealed class AcademicRecordsController(IAcademicRecordService records) : ControllerBase
{
    [HttpGet]
    public Task<RecordPage> List([FromQuery] RecordQuery query, CancellationToken ct) => records.ListAsync(query, ct);

    [HttpGet("{id:int}")]
    public Task<AcademicRecordResponse> Read(int id, CancellationToken ct) => records.ReadAsync(id, ct);

    [HttpPost, Authorize(Policy = Policies.Teacher)]
    public async Task<ActionResult<AcademicRecordResponse>> Create(RecordRequest request, CancellationToken ct)
    {
        var record = await records.CreateAsync(request, User.UserId(), ct);
        return CreatedAtAction(nameof(Read), new { id = record.AcademicRecordId }, record);
    }

    [HttpPut("{id:int}"), Authorize(Policy = Policies.Teacher)]
    public Task<AcademicRecordResponse> Update(int id, RecordRequest request, CancellationToken ct)
        => records.UpdateAsync(id, request, ct);

    [HttpDelete("{id:int}"), Authorize(Policy = Policies.Teacher)]
    public async Task<IActionResult> Delete(int id, [FromHeader(Name = "If-Match")] string? version, CancellationToken ct)
    {
        var buffer = new byte[8];
        if (version is null || version.Length != 14 || version[0] != '"' || version[^1] != '"'
            || !Convert.TryFromBase64String(version[1..^1], buffer, out var length) || length != 8)
            throw new ApiException(400, "Supply the quoted row version in If-Match.");
        await records.DeleteAsync(id, buffer, ct);
        return NoContent();
    }
}