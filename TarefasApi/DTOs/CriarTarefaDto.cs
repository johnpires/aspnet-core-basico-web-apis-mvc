using System.ComponentModel.DataAnnotations;

namespace TarefasApi.DTOs;

/// <summary>
/// Payload para criação de uma nova tarefa
/// </summary>
public class CriarTarefaDto
{
    /// <summary>Título da tarefa (3–200 caracteres)</summary>
    [Required(ErrorMessage = "O título é obrigatório")]
    [StringLength(200, MinimumLength = 3,
        ErrorMessage = "O título deve ter entre 3 e 200 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Descrição opcional (máx. 1000 caracteres)</summary>
    [StringLength(1000, ErrorMessage = "A descrição não pode ultrapassar 1000 caracteres")]
    public string? Descricao { get; set; }

    /// <summary>Prioridade de 1 (baixa) a 5 (crítica) — padrão: 3</summary>
    [Range(1, 5, ErrorMessage = "A prioridade deve ser entre 1 e 5")]
    public int Prioridade { get; set; } = 3;
}
