using InventoryManagement.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace InventoryManagement.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Error de regla de negocio: {Message}", ex.Message);
            await EscribirRespuestaErrorAsync(
                context,
                HttpStatusCode.BadRequest,
                "Regla de negocio incumplida",
                ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado en la API.");
            await EscribirRespuestaErrorAsync(
                context,
                HttpStatusCode.InternalServerError,
                "Error interno del servidor",
                "Ha ocurrido un error inesperado al procesar la solicitud.");
        }
    }

    private static async Task EscribirRespuestaErrorAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string titulo,
        string detalle)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = titulo,
            Detail = detalle,
            Instance = context.Request.Path
        };

        var json = JsonSerializer.Serialize(problemDetails);
        await context.Response.WriteAsync(json);
    }
}
