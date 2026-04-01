using System.ComponentModel.DataAnnotations;

namespace TarefasApi.DTOs;

/// <summary>
/// Payload para atualização parcial de uma tarefa (todos os campos são opcionais)
/// </summary>
public class AtualizarTarefaDto
{
    [StringLength(200, MinimumLength = 3,
        ErrorMessage = "O título deve ter entre 3 e 200 caracteres")]
    public string? Titulo { get; set; }

    [StringLength(1000, ErrorMessage = "A descrição não pode ultrapassar 1000 caracteres")]
    public string? Descricao { get; set; }

    [Range(1, 5, ErrorMessage = "A prioridade deve ser entre 1 e 5")]
    public int? Prioridade { get; set; }
}
