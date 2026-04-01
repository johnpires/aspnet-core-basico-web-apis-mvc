using System.ComponentModel.DataAnnotations;
using TarefasApi.Models;

namespace TarefasApi.DTOs;

/// <summary>
/// Payload para alteração de status de uma tarefa
/// </summary>
public class AlterarStatusDto
{
    /// <summary>Novo status a ser aplicado</summary>
    [Required(ErrorMessage = "O novo status é obrigatório")]
    public StatusTarefa NovoStatus { get; set; }
}
