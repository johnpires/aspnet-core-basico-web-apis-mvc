using TarefasApi.DTOs;
using TarefasApi.Exceptions;
using TarefasApi.Models;

namespace TarefasApi.Services;

/// <summary>
/// Implementação do serviço de tarefas com armazenamento em memória.
/// Registre como Singleton no Program.cs para manter estado entre requisições.
/// </summary>
public class TarefaService : ITarefaService
{
    private readonly List<Tarefa> _tarefas = new()
    {
        new() { Id = 1, Titulo = "Estudar ASP.NET Core", Descricao = "Completar o curso de fundamentos", Prioridade = 5 },
        new() { Id = 2, Titulo = "Criar primeira Web API", Descricao = "Projeto CRUD com ASP.NET Core", Prioridade = 4 },
        new() { Id = 3, Titulo = "Aprender Swagger", Prioridade = 3, Status = StatusTarefa.Concluida, ConcluidaEm = DateTime.UtcNow.AddHours(-2) }
    };
    private int _nextId = 4;

    public PagedResultDto<TarefaResponseDto> ObterTodas(
        int pagina, int tamanhoPagina, StatusTarefa? status, string? busca)
    {
        var query = _tarefas.AsQueryable();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(busca))
            query = query.Where(t =>
                t.Titulo.Contains(busca, StringComparison.OrdinalIgnoreCase) ||
                (t.Descricao?.Contains(busca, StringComparison.OrdinalIgnoreCase) ?? false));

        var total = query.Count();
        var totalPaginas = (int)Math.Ceiling((double)total / tamanhoPagina);

        var items = query
            .OrderByDescending(t => t.Prioridade)
            .ThenByDescending(t => t.CriadaEm)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .Select(MapToDto)
            .ToList();

        return new PagedResultDto<TarefaResponseDto>(items, total, pagina, tamanhoPagina, totalPaginas);
    }

    public TarefaResponseDto ObterPorId(int id)
    {
        var tarefa = _tarefas.FirstOrDefault(t => t.Id == id)
            ?? throw new NotFoundException($"Tarefa com ID {id} não encontrada.");
        return MapToDto(tarefa);
    }

    public TarefaResponseDto Criar(CriarTarefaDto dto)
    {
        var tarefa = new Tarefa
        {
            Id = _nextId++,
            Titulo = dto.Titulo,
            Descricao = dto.Descricao,
            Prioridade = dto.Prioridade
        };
        _tarefas.Add(tarefa);
        return MapToDto(tarefa);
    }

    public TarefaResponseDto Atualizar(int id, AtualizarTarefaDto dto)
    {
        var tarefa = _tarefas.FirstOrDefault(t => t.Id == id)
            ?? throw new NotFoundException($"Tarefa com ID {id} não encontrada.");

        if (tarefa.Status == StatusTarefa.Cancelada)
            throw new BusinessException("Tarefas canceladas não podem ser editadas.");

        if (dto.Titulo is not null) tarefa.Titulo = dto.Titulo;
        if (dto.Descricao is not null) tarefa.Descricao = dto.Descricao;
        if (dto.Prioridade.HasValue) tarefa.Prioridade = dto.Prioridade.Value;
        tarefa.AtualizadaEm = DateTime.UtcNow;

        return MapToDto(tarefa);
    }

    public void AlterarStatus(int id, StatusTarefa novoStatus)
    {
        var tarefa = _tarefas.FirstOrDefault(t => t.Id == id)
            ?? throw new NotFoundException($"Tarefa com ID {id} não encontrada.");

        if (tarefa.Status == StatusTarefa.Cancelada)
            throw new BusinessException("Tarefas canceladas não podem ter o status alterado.");

        tarefa.Status = novoStatus;
        tarefa.AtualizadaEm = DateTime.UtcNow;

        if (novoStatus == StatusTarefa.Concluida)
            tarefa.ConcluidaEm = DateTime.UtcNow;
    }

    public void Excluir(int id)
    {
        var tarefa = _tarefas.FirstOrDefault(t => t.Id == id)
            ?? throw new NotFoundException($"Tarefa com ID {id} não encontrada.");
        _tarefas.Remove(tarefa);
    }

    private static TarefaResponseDto MapToDto(Tarefa t) =>
        new(t.Id, t.Titulo, t.Descricao, t.Status, t.Status.ToString(),
            t.Prioridade, t.CriadaEm, t.AtualizadaEm, t.ConcluidaEm);
}
