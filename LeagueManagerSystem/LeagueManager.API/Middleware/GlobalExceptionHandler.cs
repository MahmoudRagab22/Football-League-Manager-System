using LeagueManager.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.API.Middleware
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> _logger, IProblemDetailsService problemDetailsService) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            int statusCode;
            string title;

            if (exception is AppException appException)
            {
                statusCode = (int)appException.StatusCode;
                title = appException.StatusCode.ToString();
            }

            else
            {
                statusCode = StatusCodes.Status500InternalServerError;
                title = "Internal Server Error";
            }

            if (statusCode < 500)
            {
                _logger.LogWarning(
                    exception,
                    "Client Error {StatusCode} on {Method} {Path} TraceId: {TraceId}",
                    statusCode,
                    httpContext.Request.Method,
                    httpContext.Request.Path,
                    httpContext.TraceIdentifier);
            }
            else
            {
                _logger.LogError(
                    exception,
                    "Server error on {Method} {Path} TraceId: {TraceId}",
                    httpContext.Request.Method,
                    httpContext.Request.Path,
                    httpContext.TraceIdentifier);
            }

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/problem+json";

            var problemDetails = new ProblemDetails
            {
                Title = title,
                Status = statusCode,
                Type = $"https://datatracker.ietf.org/doc/html/rfc9110#section-15./{statusCode}",
                Instance = httpContext.Request.Path,
                Detail = GetSafeErrorMessage(exception, httpContext)
            };

            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
            problemDetails.Extensions["timeStamp"] = DateTime.UtcNow;

            var handled = await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });

            return handled;
        }

        private static string? GetSafeErrorMessage(Exception exception, HttpContext context)
        {
            var env = context.RequestServices.GetRequiredService<IHostEnvironment>();

            if (env.IsDevelopment())
            {
                return exception.Message;
            }

            return exception is AppException
                ? exception.Message
                : "an unexpected error occurred";

        }
    
    }
}
