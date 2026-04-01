namespace TarefasApi.Exceptions;

/// <summary>
/// Exceção lançada quando um recurso solicitado não é encontrado.
/// Resulta em resposta HTTP 404.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}
