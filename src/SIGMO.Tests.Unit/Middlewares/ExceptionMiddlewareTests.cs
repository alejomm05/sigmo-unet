using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using SIGMO.Core.Domain.Exceptions;
using SIGMO.Presentation.API.Middlewares;
using Xunit;

namespace SIGMO.Tests.Unit.Middlewares;

public class ExceptionMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WithSanitaryWithhold_ReturnsRfc7807BadRequest()
    {
        // Arrange
        var exception = new SanitaryWithholdException("V-002");
        var (context, body) = await InvokeAsync(exception, "/api/milking");

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.Equal("application/problem+json", context.Response.ContentType);

        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;

        Assert.Equal("https://sigmo.unet.edu.ve/errors/sanitary-withhold", root.GetProperty("type").GetString());
        Assert.Equal(400, root.GetProperty("status").GetInt32());
        Assert.Equal("Retiro sanitario de leche activo", root.GetProperty("title").GetString());
        Assert.Equal(exception.Message, root.GetProperty("detail").GetString());
        Assert.Equal("/api/milking", root.GetProperty("instance").GetString());
        Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task InvokeAsync_WithInsufficientStock_ReturnsRfc7807BadRequest()
    {
        // Arrange
        var exception = new InsufficientStockException("Concentrado", 150m, 100m);
        var (context, body) = await InvokeAsync(exception, "/api/supplies/1/consume");

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);

        using var document = JsonDocument.Parse(body);
        Assert.Equal("https://sigmo.unet.edu.ve/errors/insufficient-stock", document.RootElement.GetProperty("type").GetString());
        Assert.Equal(exception.Message, document.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task InvokeAsync_WithKeyNotFound_ReturnsNotFound()
    {
        // Arrange
        var exception = new KeyNotFoundException("No se encontró la vaca.");
        var (context, body) = await InvokeAsync(exception, "/api/cows/123");

        // Assert
        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);

        using var document = JsonDocument.Parse(body);
        Assert.Equal("https://sigmo.unet.edu.ve/errors/not-found", document.RootElement.GetProperty("type").GetString());
        Assert.Equal(404, document.RootElement.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task InvokeAsync_WithValidationException_IncludesErrorsExtension()
    {
        // Arrange
        var exception = new ValidationException(
        [
            new ValidationFailure("Liters", "Los litros deben ser mayores que cero.")
        ]);

        var (context, body) = await InvokeAsync(exception, "/api/milking");

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);

        using var document = JsonDocument.Parse(body);
        var errors = document.RootElement.GetProperty("errors");
        var litersErrors = errors.GetProperty("Liters");

        Assert.Equal(1, litersErrors.GetArrayLength());
        Assert.Equal("Los litros deben ser mayores que cero.", litersErrors[0].GetString());
    }

    [Fact]
    public async Task InvokeAsync_WithUnhandledException_HidesDetails()
    {
        // Arrange
        var exception = new Exception("secreto interno que no debe salir");
        var (context, body) = await InvokeAsync(exception, "/api/cows");

        // Assert
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);

        using var document = JsonDocument.Parse(body);
        var detail = document.RootElement.GetProperty("detail").GetString();

        Assert.Equal("https://sigmo.unet.edu.ve/errors/internal-error", document.RootElement.GetProperty("type").GetString());
        Assert.DoesNotContain("secreto", detail, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(
            "Ocurrió un error inesperado. Intente nuevamente o contacte al administrador.",
            detail);
    }

    private static async Task<(HttpContext Context, string Body)> InvokeAsync(Exception exception, string path)
    {
        var middleware = new ExceptionMiddleware(
            _ => throw exception,
            NullLogger<ExceptionMiddleware>.Instance);

        var context = new DefaultHttpContext();
        context.Request.Path = path;
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context);

        context.Response.Body.Position = 0;
        using var reader = new StreamReader(context.Response.Body);
        var body = await reader.ReadToEndAsync();

        return (context, body);
    }
}
