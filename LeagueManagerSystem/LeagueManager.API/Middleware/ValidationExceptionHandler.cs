using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.API.Middleware
{
    public sealed class ValidationExceptionHandler(ILogger<ValidationExceptionHandler> _logger, IProblemDetailsService problemDetailsService) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {

            if (exception is not ValidationException validationException)
                return false;

            _logger.LogWarning(
                exception,
                "Client Error {StatusCode} on {Method} {Path} TraceId: {TraceId}",
                StatusCodes.Status400BadRequest,
                httpContext.Request.Method,
                httpContext.Request.Path,
                httpContext.TraceIdentifier);


            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            httpContext.Response.ContentType = "application/problem+json";

            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                  g => g.Key,
                  g => g.Select(e => e.ErrorMessage).ToArray()
                );

            var problemDetails = new ValidationProblemDetails(errors)
            {
                Title = "Validation Error",
                Detail = "One or more validation errors occurred",
                Status = StatusCodes.Status400BadRequest,
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
            problemDetails.Extensions["timeStamp"] = DateTime.UtcNow;

            var context = new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = problemDetails
            };

            return await problemDetailsService.TryWriteAsync(context);

        }
    }
}