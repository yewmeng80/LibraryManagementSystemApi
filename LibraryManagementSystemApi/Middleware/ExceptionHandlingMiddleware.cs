using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystemApi.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        context.Request.EnableBuffering();

        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var requestBody = await ReadRequestBodyAsync(context.Request);

            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred.",
                Detail = ex.Message,
                Instance = context.Request.Path
            };
            var responseBody = JsonSerializer.Serialize(problemDetails);

            logger.LogError(
                ex,
                "Unhandled exception. Request: {Method} {Path} Body={RequestBody}. Response: {StatusCode} Body={ResponseBody}",
                context.Request.Method,
                context.Request.Path,
                requestBody,
                problemDetails.Status,
                responseBody);

            if (!context.Response.HasStarted)
            {
                context.Response.Clear();
                context.Response.StatusCode = problemDetails.Status.Value;
                context.Response.ContentType = "application/problem+json";
                await context.Response.WriteAsync(responseBody);
            }
        }
    }

    private static async Task<string> ReadRequestBodyAsync(HttpRequest request)
    {
        if (!request.Body.CanSeek || request.ContentLength is null or 0)
        {
            return string.Empty;
        }

        request.Body.Position = 0;
        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        request.Body.Position = 0;

        return body;
    }
}
