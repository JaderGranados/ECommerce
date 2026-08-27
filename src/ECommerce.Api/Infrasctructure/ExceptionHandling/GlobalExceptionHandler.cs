using ECommerce.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Infrastructure.ExceptionHandling;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(
            exception,
            "Exception occurred while processing request.");

        var problemDetails = exception switch
        {
            NotFoundException notFoundException =>
                CreateNotFoundProblemDetails(
                    httpContext,
                    notFoundException),

            ValidationException validationException =>
                CreateValidationProblemDetails(
                    httpContext,
                    validationException),

            InvalidOperationException invalidOperationException =>
                CreateBadRequestProblemDetails(
                    httpContext,
                    invalidOperationException),

            _ =>
                CreateInternalServerError(
                    httpContext),
        };

        httpContext.Response.StatusCode =
            problemDetails.Status!.Value;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }

    private static ProblemDetails
        CreateValidationProblemDetails(
            HttpContext context,
            ValidationException exception)
    {
        var errors = exception.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                group => group
                    .Select(error => error.ErrorMessage)
                    .ToArray());

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Validation failed.",
            Instance = context.Request.Path
        };
    }

    private static ProblemDetails
        CreateBadRequestProblemDetails(
            HttpContext context,
            Exception exception)
    {
        return new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "The request could not be processed.",
            Detail = exception.Message,
            Instance = context.Request.Path
        };
    }

    private static ProblemDetails
        CreateInternalServerError(
            HttpContext context)
    {
        return new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred.",
            Detail = "An unexpected error occurred while processing the request.",
            Instance = context.Request.Path
        };
    }

    private static ProblemDetails CreateNotFoundProblemDetails(
        HttpContext httpContext,
        Exception exception)
    {
        return new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Resource not found",
            Detail = exception.Message,
            Instance = httpContext.Request.Path
        };
    }
}