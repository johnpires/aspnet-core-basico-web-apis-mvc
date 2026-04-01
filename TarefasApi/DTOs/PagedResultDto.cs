namespace TarefasApi.DTOs;

/// <summary>
/// Resultado paginado genérico
/// </summary>
public record PagedResultDto<T>(
    IEnumerable<T> Items,
    int Total,
    int Pagina,
    int TamanhoPagina,
    int TotalPaginas
);
