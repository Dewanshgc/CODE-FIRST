using System.Security.Claims;

namespace StudentTeacher.API.Authorization;

public static class Policies
{
    public const string Reader = "RecordReader";
    public const string Teacher = "RecordTeacher";
    public static int UserId(this ClaimsPrincipal principal) => int.Parse(principal.FindFirstValue("sub")!);
}