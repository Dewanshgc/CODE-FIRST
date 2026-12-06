using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentTeacher.API.Exceptions;

namespace StudentTeacher.API.Middleware;

public sealed class ApiExceptionHandler(IProblemDetailsService problems, ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception error, CancellationToken ct)
    {
        var status = error is ApiException expected ? expected.Status : 500;
        var detail = error switch
        {
            ApiException known => known.Message,
            DbUpdateException => "The database could not save the changes.",
            _ => "An unexpected server error occurred."
        };
        if (status == 500)
            logger.LogError("Request {TraceId} failed with {ExceptionType}", context.TraceIdentifier, error.GetType().Name);
        context.Response.StatusCode = status;
        var problem = new ProblemDetails { Status = status, Detail = detail };
        if (!await problems.TryWriteAsync(new ProblemDetailsContext { HttpContext = context, ProblemDetails = problem }))
            await context.Response.WriteAsJsonAsync(problem, contentType: "application/problem+json", options: null, cancellationToken: ct);
        return true;
    }
}