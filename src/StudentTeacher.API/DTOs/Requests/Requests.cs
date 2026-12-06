using System.ComponentModel.DataAnnotations;
using StudentTeacher.API.Enums;

namespace StudentTeacher.API.DTOs.Requests;

public sealed record RegisterRequest(
    [Required, StringLength(100)] string Name,
    [Required] DateOnly? DateOfBirth,
    [Required] Role? Designation,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128, MinimumLength = 8)] string Password,
    [Required, StringLength(128)] string ConfirmPassword) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Password != ConfirmPassword)
            yield return new ValidationResult("Passwords must match.", [nameof(ConfirmPassword)]);
    }
}

public sealed record LoginRequest(
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128)] string Password);

public sealed record RecordRequest(
    [Required, StringLength(150)] string Title,
    [StringLength(1000)] string? Description,
    [Required, StringLength(100)] string Subject,
    [Required] RecordStatus? Status,
    byte[]? RowVersion);

public sealed class RecordQuery
{
    [Range(1, 10000000)] public int Page { get; init; } = 1;
    [Range(1, 100)] public int PageSize { get; init; } = 10;
    [StringLength(150)] public string? Search { get; init; }
    public RecordStatus? Status { get; init; }
}
