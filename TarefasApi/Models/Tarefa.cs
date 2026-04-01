namespace TarefasApi.Models;

/// <summary>
/// Entidade de domínio representando uma tarefa
/// </summary>
public class Tarefa
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;

    /// <summary>Prioridade de 1 (baixa) a 5 (crítica)</summary>
    public int Prioridade { get; set; } = 3;

    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;

    public DateTime? AtualizadaEm { get; set; }

    public DateTime? ConcluidaEm { get; set; }
}
