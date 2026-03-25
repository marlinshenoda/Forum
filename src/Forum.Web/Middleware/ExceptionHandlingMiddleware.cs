using FluentValidation;
using Forum.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Forum.Web.Middleware
{
    /// <summary>
    /// Middleware for handling exceptions and returning standardized error responses in HTTP APIs.
    /// </summary>
    /// <param name="next">The next middleware in the request pipeline.</param>
    /// <param name="logger">The logger used to record exception details.</param>
    public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        /// <summary>
        /// Processes the HTTP request and handles exceptions by returning standardized problem details responses.
        /// </summary>
        /// <param name="context">The current HTTP context.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Passes the request down the pipeline.
                // If no exception is thrown, the response flows back normally.
                await next(context);
            }
            catch (ValidationException ex)
            {
                // HTTP 400 Bad Request
                // Thrown by MediatR's validation pipeline behaviour when a
                // command or query fails AbstractValidator rules.
                var errors = ex.Errors.GroupBy(e => e.PropertyName)
                                      .ToDictionary(
                                          g => g.Key,
                                          g => g.Select(e => e.ErrorMessage).ToArray());

                var problem = new ProblemDetails
                {
                    Title = "Validation failed",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = "One or more validation errors occured.",
                    Extensions = { ["errors"] = errors }
                };

                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(problem);
            }
            catch (UnauthorizedAccessException ex)
            {
                // HTTP 403 Forbidden
                // Thrown by the application layers handlers when a user is authenticated but
                // does not have permission for an action — for example, trying to
                // delete another user's thread without Admin role.
                var problem = new ProblemDetails
                {
                    Title = "Unauthorized",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = ex.Message
                };

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(problem);
            }
            catch (KeyNotFoundException ex)
            {
                // HTTP 404 Not Found
                // Thrown by the application layer handlesrs when a requested entity
                // doesn't exist in the database.
                var problem = new ProblemDetails
                {
                    Title = "Not found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = ex.Message
                };

                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsJsonAsync(problem);
            }
            catch (ConflictException ex)
            {
                // HTTP 409 Conflict
                // Thrown by the application layer handlers when a create or update would violate
                // a uniqueness constraint (e.g. duplicate category name).
                var problem = new ProblemDetails
                {
                    Title = "Conflict",
                    Status = StatusCodes.Status409Conflict,
                    Detail = ex.Message
                };

                context.Response.StatusCode = StatusCodes.Status409Conflict;
                await context.Response.WriteAsJsonAsync(problem);
            }
            catch (Exception ex)
            {
                // HTTP 500 Interntal Server Error
                // Any unrecognised exception reaches here. The full exception
                // (including stack trace) is logged server-side for debugging,
                // but only a generic message is returned to the client.
                logger.LogError(ex, "Unhandled exception");

                var problem = new ProblemDetails
                {
                    Title = "Internal server error",
                    Status = StatusCodes.Status500InternalServerError,
                    Detail = "An unexpected error occured."
                };

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(problem);
            }
        }
    }
    
}
