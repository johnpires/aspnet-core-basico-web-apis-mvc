using TarefasApi.Exceptions;

namespace TarefasApi.Middleware;

/// <summary>
/// Middleware que intercepta todas as exceções não tratadas e retorna
/// respostas de erro padronizadas no formato ProblemDetails (RFC 7807).
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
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
        catch (NotFoundException ex)
        {
            _logger.LogWarning("Recurso não encontrado: {Message}", ex.Message);
            await WriteErrorAsync(context, 404, "Não Encontrado", ex.Message);
        }
        catch (BusinessException ex)
        {
            _logger.LogWarning("Regra de negócio violada: {Message}", ex.Message);
            await WriteErrorAsync(context, ex.StatusCode, "Erro de Negócio", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado na requisição {Method} {Path}",
                context.Request.Method, context.Request.Path);
            await WriteErrorAsync(context, 500, "Erro Interno do Servidor",
                "Ocorreu um erro inesperado. Tente novamente mais tarde.");
        }
    }

    private static async Task WriteErrorAsync(
        HttpContext context, int status, string title, string detail)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(new
        {
            status,
            title,
            detail,
            instance = context.Request.Path.Value,
            timestamp = DateTime.UtcNow
        });
    }
}
