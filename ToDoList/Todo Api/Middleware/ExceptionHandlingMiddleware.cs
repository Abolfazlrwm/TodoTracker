using Microsoft.AspNetCore.Mvc;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Domain.Exceptions;

namespace Todo_Api.Middleware
{

    /// - NotFoundException => 404
    /// - DomainException   => 400
    /// - ValidationException => 422
    public class ExceptionHandlingMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                var (status, problem) = Map(ex);
                context.Response.ContentType = "application/problem+json";
                context.Response.StatusCode = status;
                await context.Response.WriteAsJsonAsync(problem);
            }
        }
        private static (int, ProblemDetails) Map(Exception ex)
        {
            return ex switch
            {
                NotFoundException nf => (StatusCodes.Status404NotFound,
                    new ProblemDetails { Title = "Not Found", Detail = nf.Message, Status = StatusCodes.Status404NotFound }),

                DomainException de => (StatusCodes.Status400BadRequest,
                    new ProblemDetails { Title = "Domain Error", Detail = de.Message, Status = StatusCodes.Status400BadRequest }),

                FluentValidation.ValidationException ve =>
                    (StatusCodes.Status422UnprocessableEntity,
                        new ValidationProblemDetails(
                            ve.Errors.GroupBy(e => e.PropertyName)
                                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
                        { Title = "Validation Failed", Status = StatusCodes.Status422UnprocessableEntity }),

                _ => (StatusCodes.Status500InternalServerError,
                    new ProblemDetails { Title = "Server Error", Detail = ex.Message, Status = StatusCodes.Status500InternalServerError })
            };
        }

       
    }
}