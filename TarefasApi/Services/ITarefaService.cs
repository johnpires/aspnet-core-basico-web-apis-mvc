using TarefasApi.DTOs;
using TarefasApi.Models;

namespace TarefasApi.Services;

/// <summary>
/// Contrato do serviço de tarefas
/// </summary>
public interface ITarefaService
{
    /// <summary>Lista tarefas com suporte a paginação e filtros</summary>
    PagedResultDto<TarefaResponseDto> ObterTodas(
        int pagina, int tamanhoPagina,
        StatusTarefa? status, string? busca);

    /// <summary>Busca uma tarefa pelo ID</summary>
    /// <exception cref="Exceptions.NotFoundException">Se não encontrada</exception>
    TarefaResponseDto ObterPorId(int id);

    /// <summary>Cria uma nova tarefa</summary>
    TarefaResponseDto Criar(CriarTarefaDto dto);

    /// <summary>Atualiza campos de uma tarefa existente (PATCH semântico)</summary>
    /// <exception cref="Exceptions.NotFoundException">Se não encontrada</exception>
    /// <exception cref="Exceptions.BusinessException">Se tarefa estiver cancelada</exception>
    TarefaResponseDto Atualizar(int id, AtualizarTarefaDto dto);

    /// <summary>Altera o status de uma tarefa</summary>
    /// <exception cref="Exceptions.NotFoundException">Se não encontrada</exception>
    /// <exception cref="Exceptions.BusinessException">Se transição inválida</exception>
    void AlterarStatus(int id, StatusTarefa novoStatus);

    /// <summary>Remove uma tarefa permanentemente</summary>
    /// <exception cref="Exceptions.NotFoundException">Se não encontrada</exception>
    void Excluir(int id);
}
