using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using SIGMO.Core.Domain.Exceptions;

namespace SIGMO.Presentation.API.Middlewares;

/// <summary>
/// Middleware global de excepciones. Devuelve siempre RFC 7807 (application/problem+json).
/// </summary>
public sealed class ExceptionMiddleware
{
    private const string ErrorTypeBaseUrl = "https://sigmo.unet.edu.ve/errors/";

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (UnauthorizedAccessException ex)
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(new
            {
                type = "https://tools.ietf.org/html/rfc7235#section-3.1",
                title = "Unauthorized",
                status = 401,
                detail = ex.Message,
                instance = context.Request.Path.Value
            }, options: null, contentType: "application/problem+json");
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, errorType, title, detail) = MapException(exception);

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "Error no controlado procesando {Method} {Path} (traceId: {TraceId})",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning(
                "Excepción de negocio {ExceptionType} ({StatusCode}) procesando {Method} {Path} (traceId: {TraceId})",
                exception.GetType().Name,
                statusCode,
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);
        }

        if (context.Response.HasStarted)
        {
            _logger.LogWarning("La respuesta ya había iniciado; no se puede escribir el ProblemDetails.");
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;

        var problem = new ProblemDetails
        {
            Type = $"{ErrorTypeBaseUrl}{errorType}",
            Title = title,
            Status = statusCode,
            Detail = detail,
            Instance = context.Request.Path.Value
        };

        problem.Extensions["traceId"] = context.TraceIdentifier;

        if (exception is ValidationException validationException)
        {
            problem.Extensions["errors"] = validationException.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).ToArray());
        }

        // Nunca se expone el stack trace, ni siquiera en producción.
        await context.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: context.RequestAborted);
    }

    private static (int StatusCode, string ErrorType, string Title, string Detail) MapException(Exception exception)
    {
        return exception switch
        {
            SanitaryWithholdException => (
                StatusCodes.Status400BadRequest,
                "sanitary-withhold",
                "Retiro sanitario de leche activo",
                exception.Message),

            InsufficientStockException => (
                StatusCodes.Status400BadRequest,
                "insufficient-stock",
                "Stock insuficiente",
                exception.Message),

            ValidationException => (
                StatusCodes.Status400BadRequest,
                "validation-error",
                "Datos inválidos",
                "Uno o más campos no son válidos. Revisa el detalle de los errores."),

            DomainException => (
                StatusCodes.Status400BadRequest,
                "domain-error",
                "Regla de negocio violada",
                exception.Message),

            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                "not-found",
                "Recurso no encontrado",
                exception.Message),

            InvalidOperationException => (
                StatusCodes.Status400BadRequest,
                "invalid-operation",
                "Operación inválida",
                exception.Message),

            _ => (
                StatusCodes.Status500InternalServerError,
                "internal-error",
                "Error interno del servidor",
                "Ocurrió un error inesperado. Intente nuevamente o contacte al administrador.")
        };
    }
}
