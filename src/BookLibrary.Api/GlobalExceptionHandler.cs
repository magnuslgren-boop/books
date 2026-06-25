using BookLibrary.Domain.Contracts;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Api;

public class GlobalExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, message) = exception switch
        {
            ArgumentException ex => (StatusCodes.Status400BadRequest, ex.Message),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "The item was modified by another request. Please try again."),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized request"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(new ErrorResponseDto(message), cancellationToken);

        return true;
    }
}
