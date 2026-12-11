using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TSP_LAB1.Exceptions;

namespace TSP_LAB1.ExceptionHandlers;

public sealed class DuplicateCategorySlugExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not DuplicateCategorySlugException)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Duplicate category slug",
            Detail = exception.Message
        }, options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}