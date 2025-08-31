using System.Text;
using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;

namespace Api.Middleware;

public class ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<ErrorHandlerMiddleware> _logger = logger;

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (TaskCanceledException)
        {
            await HandleOperationCanceledException(context);
        }
        catch (OperationCanceledException)
        {
            await HandleOperationCanceledException(context);
        }
        catch (ValidationException error)
        {
            await HandleValidationException(context, error);
        }
        catch (Application.Uteis.ApplicationException error2)
        {
            await HandleApplicationException(context, error2);
        }
        catch (Exception ex3)
        {
            await HandleException(context, ex3, 500);
        }
    }

    private static async Task HandleApplicationException(HttpContext context, Application.Uteis.ApplicationException error)
    {
        context.Response.Clear();
        context.Response.StatusCode = 400;
        context.Response.ContentType = "application/json";
        string text = JsonSerializer.Serialize(error.Message);
        await context.Response.WriteAsync(text, Encoding.UTF8);
    }

    private async Task HandleValidationException(HttpContext context, ValidationException error)
    {
        context.Response.Clear();
        context.Response.StatusCode = 400;
        context.Response.ContentType = "application/json";
        var data = error.Errors.Select((ValidationFailure x) => new { x.ErrorMessage, x.PropertyName });
        await WriteJsonResponse(context, data);
    }

    private Task HandleOperationCanceledException(HttpContext context)
    {
        context.Response.Clear();
        context.Response.StatusCode = 204;
        return Task.CompletedTask;
    }

    private async Task HandleException(HttpContext context, Exception ex, int statusCode)
    {
        _logger.LogError(ex, "Erro Interno no Servidor: {Message}", ex.Message);
        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var result = JsonSerializer.Serialize(new
        {
            titulo = "Erro Interno no Servidor",
            detalhe = "Ocorreu um erro inesperado. Tente novamente mais tarde ou entre em contato com o suporte.",
            status = statusCode,
            horario = DateTime.UtcNow
        });

        await context.Response.WriteAsync(result, Encoding.UTF8);
    }

    private async Task WriteJsonResponse(HttpContext context, object data)
    {
        string text = JsonSerializer.Serialize(data);
        await context.Response.WriteAsync(text, Encoding.UTF8);
    }
}
