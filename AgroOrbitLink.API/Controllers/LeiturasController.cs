using AgroOrbitLink.API.DTOs;
using AgroOrbitLink.Domain.Entities;
using AgroOrbitLink.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroOrbitLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LeiturasController : ControllerBase
{
    private readonly AppDbContext _context;

    public LeiturasController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista todas as leituras de sensores.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LeituraSensorResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LeituraSensorResponseDto>>> GetAll()
    {
        var leituras = await _context.LeiturasSensor
            .Include(l => l.Sensor)
            .AsNoTracking()
            .OrderByDescending(l => l.DataHoraLeitura)
            .ToListAsync();

        var response = leituras.Select(MapToResponse);
        return Ok(response);
    }

    /// <summary>
    /// Busca uma leitura pelo ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(LeituraSensorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LeituraSensorResponseDto>> GetById(int id)
    {
        var leitura = await _context.LeiturasSensor
            .Include(l => l.Sensor)
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id);

        if (leitura is null)
            return NotFound(new { message = $"Leitura com ID {id} não encontrada." });

        return Ok(MapToResponse(leitura));
    }

    /// <summary>
    /// Registra uma nova leitura de sensor.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(LeituraSensorResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LeituraSensorResponseDto>> Create([FromBody] LeituraSensorRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var sensorExiste = await _context.Sensores.AnyAsync(s => s.Id == dto.SensorId);
        if (!sensorExiste)
            return BadRequest(new { message = $"Sensor com ID {dto.SensorId} não encontrado." });

        var leitura = new LeituraSensor
        {
            SensorId = dto.SensorId,
            UmidadeSolo = dto.UmidadeSolo,
            TemperaturaAr = dto.TemperaturaAr,
            DataHoraLeitura = DateTime.UtcNow
        };

        _context.LeiturasSensor.Add(leitura);
        await _context.SaveChangesAsync();

        await _context.Entry(leitura).Reference(l => l.Sensor).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = leitura.Id }, MapToResponse(leitura));
    }

    /// <summary>
    /// Remove uma leitura de sensor.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var leitura = await _context.LeiturasSensor.FindAsync(id);

        if (leitura is null)
            return NotFound(new { message = $"Leitura com ID {id} não encontrada." });

        _context.LeiturasSensor.Remove(leitura);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static LeituraSensorResponseDto MapToResponse(LeituraSensor l) => new()
    {
        Id = l.Id,
        SensorId = l.SensorId,
        TipoSensor = l.Sensor?.Tipo ?? "",
        UmidadeSolo = l.UmidadeSolo,
        TemperaturaAr = l.TemperaturaAr,
        DataHoraLeitura = l.DataHoraLeitura
    };
}
