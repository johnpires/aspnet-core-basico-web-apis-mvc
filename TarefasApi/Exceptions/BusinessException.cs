namespace TarefasApi.Exceptions;

/// <summary>
/// Exceção lançada quando uma regra de negócio é violada.
/// Resulta em resposta HTTP 400 (ou outro código configurado).
/// </summary>
public class BusinessException : Exception
{
    public int StatusCode { get; }

    public BusinessException(string message, int statusCode = 400)
        : base(message)
    {
        StatusCode = statusCode;
    }
}
