using Microsoft.AspNetCore.Diagnostics;

namespace MiniBank.Accounts.Api.Infrastructure;

public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetails, 
    ILogger<GlobalExceptionHandler> logger) :IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext ctx, Exception ex, CancellationToken ct)
    {
        logger.LogError(ex, "Unhandled exception. TraceId {TraceId}", ctx.TraceIdentifier);

        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx,
            ProblemDetails = { Title = "An unexpected error occurred." }
            // no ex.Message, no stack trace: those stay in the log
        });
    }
}