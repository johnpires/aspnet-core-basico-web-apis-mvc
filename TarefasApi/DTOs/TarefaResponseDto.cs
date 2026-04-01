using TarefasApi.Models;

namespace TarefasApi.DTOs;

/// <summary>
/// Representação de uma tarefa retornada pela API
/// </summary>
public record TarefaResponseDto(
    int Id,
    string Titulo,
    string? Descricao,
    StatusTarefa Status,
    string StatusNome,
    int Prioridade,
    DateTime CriadaEm,
    DateTime? AtualizadaEm,
    DateTime? ConcluidaEm
);
