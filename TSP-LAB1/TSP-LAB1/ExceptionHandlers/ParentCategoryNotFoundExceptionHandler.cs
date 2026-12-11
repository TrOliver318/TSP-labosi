using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TSP_LAB1.Exceptions;

namespace TSP_LAB1.ExceptionHandlers;

public sealed class ParentCategoryNotFoundExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ParentCategoryNotFoundException)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status404NotFound;

        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Parent category not found",
            Detail = exception.Message
        }, options: null,
           contentType: "application/problem+json",
           cancellationToken: cancellationToken);

        return true;
    }
}