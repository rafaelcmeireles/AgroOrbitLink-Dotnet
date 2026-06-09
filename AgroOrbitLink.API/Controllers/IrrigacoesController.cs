using AgroOrbitLink.API.DTOs;
using AgroOrbitLink.Domain.Entities;
using AgroOrbitLink.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroOrbitLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class IrrigacoesController : ControllerBase
{
    private readonly AppDbContext _context;

    public IrrigacoesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista todos os registros de irrigação.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<RegistroIrrigacaoResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<RegistroIrrigacaoResponseDto>>> GetAll()
    {
        var irrigacoes = await _context.RegistrosIrrigacao
            .Include(i => i.Propriedade)
            .AsNoTracking()
            .OrderByDescending(i => i.DataHoraInicio)
            .ToListAsync();

        var response = irrigacoes.Select(MapToResponse);
        return Ok(response);
    }

    /// <summary>
    /// Busca um registro de irrigação pelo ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(RegistroIrrigacaoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegistroIrrigacaoResponseDto>> GetById(int id)
    {
        var irrigacao = await _context.RegistrosIrrigacao
            .Include(i => i.Propriedade)
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id);

        if (irrigacao is null)
            return NotFound(new { message = $"Registro de irrigação com ID {id} não encontrado." });

        return Ok(MapToResponse(irrigacao));
    }

    /// <summary>
    /// Cria um novo registro de irrigação.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(RegistroIrrigacaoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RegistroIrrigacaoResponseDto>> Create([FromBody] RegistroIrrigacaoRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var propriedadeExiste = await _context.Propriedades.AnyAsync(p => p.Id == dto.PropriedadeId);
        if (!propriedadeExiste)
            return BadRequest(new { message = $"Propriedade com ID {dto.PropriedadeId} não encontrada." });

        var irrigacao = new RegistroIrrigacao
        {
            PropriedadeId = dto.PropriedadeId,
            DataHoraInicio = dto.DataHoraInicio,
            DataHoraFim = dto.DataHoraFim,
            VolumeAguaLitros = dto.VolumeAguaLitros,
            Origem = dto.Origem,
            BloqueadaPorPrevisao = dto.BloqueadaPorPrevisao
        };

        _context.RegistrosIrrigacao.Add(irrigacao);
        await _context.SaveChangesAsync();

        await _context.Entry(irrigacao).Reference(i => i.Propriedade).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = irrigacao.Id }, MapToResponse(irrigacao));
    }

    /// <summary>
    /// Atualiza um registro de irrigação.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(RegistroIrrigacaoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RegistroIrrigacaoResponseDto>> Update(int id, [FromBody] RegistroIrrigacaoRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var irrigacao = await _context.RegistrosIrrigacao
            .Include(i => i.Propriedade)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (irrigacao is null)
            return NotFound(new { message = $"Registro de irrigação com ID {id} não encontrado." });

        irrigacao.PropriedadeId = dto.PropriedadeId;
        irrigacao.DataHoraInicio = dto.DataHoraInicio;
        irrigacao.DataHoraFim = dto.DataHoraFim;
        irrigacao.VolumeAguaLitros = dto.VolumeAguaLitros;
        irrigacao.Origem = dto.Origem;
        irrigacao.BloqueadaPorPrevisao = dto.BloqueadaPorPrevisao;

        await _context.SaveChangesAsync();

        return Ok(MapToResponse(irrigacao));
    }

    /// <summary>
    /// Remove um registro de irrigação.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var irrigacao = await _context.RegistrosIrrigacao.FindAsync(id);

        if (irrigacao is null)
            return NotFound(new { message = $"Registro de irrigação com ID {id} não encontrado." });

        _context.RegistrosIrrigacao.Remove(irrigacao);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static RegistroIrrigacaoResponseDto MapToResponse(RegistroIrrigacao i) => new()
    {
        Id = i.Id,
        PropriedadeId = i.PropriedadeId,
        NomePropriedade = i.Propriedade?.Nome ?? "",
        DataHoraInicio = i.DataHoraInicio,
        DataHoraFim = i.DataHoraFim,
        VolumeAguaLitros = i.VolumeAguaLitros,
        Origem = i.Origem,
        BloqueadaPorPrevisao = i.BloqueadaPorPrevisao
    };
}
