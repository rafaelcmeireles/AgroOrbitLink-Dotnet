using AgroOrbitLink.API.DTOs;
using AgroOrbitLink.Domain.Entities;
using AgroOrbitLink.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroOrbitLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AlertasController : ControllerBase
{
    private readonly AppDbContext _context;

    public AlertasController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista todos os alertas climáticos.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AlertaClimaticoResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AlertaClimaticoResponseDto>>> GetAll()
    {
        var alertas = await _context.AlertasClimaticos
            .Include(a => a.Propriedade)
            .AsNoTracking()
            .OrderByDescending(a => a.DataEmissao)
            .ToListAsync();

        var response = alertas.Select(MapToResponse);
        return Ok(response);
    }

    /// <summary>
    /// Busca um alerta climático pelo ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AlertaClimaticoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlertaClimaticoResponseDto>> GetById(int id)
    {
        var alerta = await _context.AlertasClimaticos
            .Include(a => a.Propriedade)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (alerta is null)
            return NotFound(new { message = $"Alerta com ID {id} não encontrado." });

        return Ok(MapToResponse(alerta));
    }

    /// <summary>
    /// Cria um novo alerta climático.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(AlertaClimaticoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AlertaClimaticoResponseDto>> Create([FromBody] AlertaClimaticoRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var propriedadeExiste = await _context.Propriedades.AnyAsync(p => p.Id == dto.PropriedadeId);
        if (!propriedadeExiste)
            return BadRequest(new { message = $"Propriedade com ID {dto.PropriedadeId} não encontrada." });

        var alerta = new AlertaClimatico
        {
            PropriedadeId = dto.PropriedadeId,
            TipoAlerta = dto.TipoAlerta,
            Descricao = dto.Descricao,
            FonteDados = dto.FonteDados,
            Severidade = dto.Severidade,
            DataEmissao = DateTime.UtcNow,
            Lido = false
        };

        _context.AlertasClimaticos.Add(alerta);
        await _context.SaveChangesAsync();

        await _context.Entry(alerta).Reference(a => a.Propriedade).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = alerta.Id }, MapToResponse(alerta));
    }

    /// <summary>
    /// Atualiza um alerta climático (ex: marcar como lido).
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(AlertaClimaticoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AlertaClimaticoResponseDto>> Update(int id, [FromBody] AlertaClimaticoRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var alerta = await _context.AlertasClimaticos
            .Include(a => a.Propriedade)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (alerta is null)
            return NotFound(new { message = $"Alerta com ID {id} não encontrado." });

        alerta.PropriedadeId = dto.PropriedadeId;
        alerta.TipoAlerta = dto.TipoAlerta;
        alerta.Descricao = dto.Descricao;
        alerta.FonteDados = dto.FonteDados;
        alerta.Severidade = dto.Severidade;

        await _context.SaveChangesAsync();

        return Ok(MapToResponse(alerta));
    }

    /// <summary>
    /// Marca um alerta como lido.
    /// </summary>
    [HttpPatch("{id}/lido")]
    [ProducesResponseType(typeof(AlertaClimaticoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlertaClimaticoResponseDto>> MarcarComoLido(int id)
    {
        var alerta = await _context.AlertasClimaticos
            .Include(a => a.Propriedade)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (alerta is null)
            return NotFound(new { message = $"Alerta com ID {id} não encontrado." });

        alerta.Lido = true;
        await _context.SaveChangesAsync();

        return Ok(MapToResponse(alerta));
    }

    /// <summary>
    /// Remove um alerta climático.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var alerta = await _context.AlertasClimaticos.FindAsync(id);

        if (alerta is null)
            return NotFound(new { message = $"Alerta com ID {id} não encontrado." });

        _context.AlertasClimaticos.Remove(alerta);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static AlertaClimaticoResponseDto MapToResponse(AlertaClimatico a) => new()
    {
        Id = a.Id,
        PropriedadeId = a.PropriedadeId,
        NomePropriedade = a.Propriedade?.Nome ?? "",
        TipoAlerta = a.TipoAlerta,
        Descricao = a.Descricao,
        FonteDados = a.FonteDados,
        Severidade = a.Severidade,
        DataEmissao = a.DataEmissao,
        Lido = a.Lido
    };
}
