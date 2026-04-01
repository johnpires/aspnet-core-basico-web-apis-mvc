namespace TarefasApi.Models;

/// <summary>
/// Status possíveis de uma tarefa
/// </summary>
public enum StatusTarefa
{
    /// <summary>Tarefa criada mas não iniciada</summary>
    Pendente = 0,

    /// <summary>Tarefa em progresso</summary>
    EmAndamento = 1,

    /// <summary>Tarefa finalizada com sucesso</summary>
    Concluida = 2,

    /// <summary>Tarefa cancelada (não pode ser editada)</summary>
    Cancelada = 3
}
