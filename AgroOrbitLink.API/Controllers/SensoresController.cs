using AgroOrbitLink.API.DTOs;
using AgroOrbitLink.Domain.Entities;
using AgroOrbitLink.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroOrbitLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SensoresController : ControllerBase
{
    private readonly AppDbContext _context;

    public SensoresController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista todos os sensores cadastrados.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SensorResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SensorResponseDto>>> GetAll()
    {
        var sensores = await _context.Sensores
            .Include(s => s.Propriedade)
            .Include(s => s.Leituras)
            .AsNoTracking()
            .ToListAsync();

        var response = sensores.Select(MapToResponse);
        return Ok(response);
    }

    /// <summary>
    /// Busca um sensor pelo ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(SensorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SensorResponseDto>> GetById(int id)
    {
        var sensor = await _context.Sensores
            .Include(s => s.Propriedade)
            .Include(s => s.Leituras)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sensor is null)
            return NotFound(new { message = $"Sensor com ID {id} não encontrado." });

        return Ok(MapToResponse(sensor));
    }

    /// <summary>
    /// Cadastra um novo sensor vinculado a uma propriedade.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SensorResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SensorResponseDto>> Create([FromBody] SensorRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var propriedadeExiste = await _context.Propriedades.AnyAsync(p => p.Id == dto.PropriedadeId);
        if (!propriedadeExiste)
            return BadRequest(new { message = $"Propriedade com ID {dto.PropriedadeId} não encontrada." });

        var sensor = new Sensor
        {
            PropriedadeId = dto.PropriedadeId,
            Tipo = dto.Tipo,
            Modelo = dto.Modelo,
            Status = dto.Status,
            DataInstalacao = DateTime.UtcNow
        };

        _context.Sensores.Add(sensor);
        await _context.SaveChangesAsync();

        // Reload with navigation property
        await _context.Entry(sensor).Reference(s => s.Propriedade).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = sensor.Id }, MapToResponse(sensor));
    }

    /// <summary>
    /// Atualiza um sensor existente.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SensorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SensorResponseDto>> Update(int id, [FromBody] SensorRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var sensor = await _context.Sensores
            .Include(s => s.Propriedade)
            .Include(s => s.Leituras)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sensor is null)
            return NotFound(new { message = $"Sensor com ID {id} não encontrado." });

        var propriedadeExiste = await _context.Propriedades.AnyAsync(p => p.Id == dto.PropriedadeId);
        if (!propriedadeExiste)
            return BadRequest(new { message = $"Propriedade com ID {dto.PropriedadeId} não encontrada." });

        sensor.PropriedadeId = dto.PropriedadeId;
        sensor.Tipo = dto.Tipo;
        sensor.Modelo = dto.Modelo;
        sensor.Status = dto.Status;

        await _context.SaveChangesAsync();

        return Ok(MapToResponse(sensor));
    }

    /// <summary>
    /// Remove um sensor e todas as leituras associadas.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var sensor = await _context.Sensores.FindAsync(id);

        if (sensor is null)
            return NotFound(new { message = $"Sensor com ID {id} não encontrado." });

        _context.Sensores.Remove(sensor);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static SensorResponseDto MapToResponse(Sensor s) => new()
    {
        Id = s.Id,
        PropriedadeId = s.PropriedadeId,
        NomePropriedade = s.Propriedade?.Nome ?? "",
        Tipo = s.Tipo,
        Modelo = s.Modelo,
        Status = s.Status,
        DataInstalacao = s.DataInstalacao,
        TotalLeituras = s.Leituras?.Count ?? 0
    };
}
