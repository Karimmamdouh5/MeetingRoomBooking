using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoomBooking.Api.Errors;

public sealed class ApiExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not ApiException apiException)
            return false;

        context.Response.StatusCode = apiException.StatusCode;
        var problem = new ProblemDetails
        {
            Status = apiException.StatusCode,
            Title = apiException.StatusCode switch
            {
                400 => "Invalid request",
                404 => "Not found",
                409 => "Booking conflict",
                503 => "Database busy",
                _ => "Request failed"
            },
            Detail = apiException.Message
        };
        await context.Response.WriteAsJsonAsync(problem, ct);
        return true;
    }
}
