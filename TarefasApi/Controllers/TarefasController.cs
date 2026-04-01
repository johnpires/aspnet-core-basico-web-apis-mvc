using Microsoft.AspNetCore.Mvc;
using TarefasApi.DTOs;
using TarefasApi.Models;
using TarefasApi.Services;

namespace TarefasApi.Controllers;

/// <summary>
/// Gerenciamento de tarefas — CRUD completo com paginação, filtros e busca
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TarefasController : ControllerBase
{
    private readonly ITarefaService _service;

    public TarefasController(ITarefaService service) => _service = service;

    /// <summary>
    /// Lista todas as tarefas com paginação e filtros opcionais
    /// </summary>
    /// <param name="pagina">Número da página (mín: 1)</param>
    /// <param name="tamanhoPagina">Itens por página (1–50)</param>
    /// <param name="status">Filtrar por status (0=Pendente, 1=EmAndamento, 2=Concluida, 3=Cancelada)</param>
    /// <param name="busca">Texto para busca no título e descrição</param>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<TarefaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<PagedResultDto<TarefaResponseDto>> GetAll(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 10,
        [FromQuery] StatusTarefa? status = null,
        [FromQuery] string? busca = null)
    {
        if (pagina < 1)
            return BadRequest("O número da página deve ser maior ou igual a 1.");

        if (tamanhoPagina < 1 || tamanhoPagina > 50)
            return BadRequest("O tamanho da página deve estar entre 1 e 50.");

        return Ok(_service.ObterTodas(pagina, tamanhoPagina, status, busca));
    }

    /// <summary>
    /// Busca uma tarefa pelo ID
    /// </summary>
    /// <param name="id">ID da tarefa</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TarefaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TarefaResponseDto> GetById(int id)
        => Ok(_service.ObterPorId(id));

    /// <summary>
    /// Cria uma nova tarefa
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TarefaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<TarefaResponseDto> Create([FromBody] CriarTarefaDto dto)
    {
        var tarefa = _service.Criar(dto);
        return CreatedAtAction(nameof(GetById), new { id = tarefa.Id }, tarefa);
    }

    /// <summary>
    /// Atualiza campos de uma tarefa (PATCH — todos os campos são opcionais)
    /// </summary>
    /// <param name="id">ID da tarefa</param>
    [HttpPatch("{id:int}")]
    [ProducesResponseType(typeof(TarefaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TarefaResponseDto> Update(int id, [FromBody] AtualizarTarefaDto dto)
        => Ok(_service.Atualizar(id, dto));

    /// <summary>
    /// Altera o status de uma tarefa
    /// </summary>
    /// <param name="id">ID da tarefa</param>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult AlterarStatus(int id, [FromBody] AlterarStatusDto dto)
    {
        _service.AlterarStatus(id, dto.NovoStatus);
        return NoContent();
    }

    /// <summary>
    /// Remove uma tarefa permanentemente
    /// </summary>
    /// <param name="id">ID da tarefa</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        _service.Excluir(id);
        return NoContent();
    }
}
