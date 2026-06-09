using AgroOrbitLink.API.DTOs;
using AgroOrbitLink.Domain.Entities;
using AgroOrbitLink.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgroOrbitLink.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PropriedadesController : ControllerBase
{
    private readonly AppDbContext _context;

    public PropriedadesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista todas as propriedades cadastradas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PropriedadeResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PropriedadeResponseDto>>> GetAll()
    {
        var propriedades = await _context.Propriedades
            .Include(p => p.Sensores)
            .Include(p => p.Alertas)
            .AsNoTracking()
            .ToListAsync();

        var response = propriedades.Select(MapToResponse);
        return Ok(response);
    }

    /// <summary>
    /// Busca uma propriedade pelo ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PropriedadeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PropriedadeResponseDto>> GetById(int id)
    {
        var propriedade = await _context.Propriedades
            .Include(p => p.Sensores)
            .Include(p => p.Alertas)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (propriedade is null)
            return NotFound(new { message = $"Propriedade com ID {id} não encontrada." });

        return Ok(MapToResponse(propriedade));
    }

    /// <summary>
    /// Cria uma nova propriedade.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PropriedadeResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PropriedadeResponseDto>> Create([FromBody] PropriedadeRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var propriedade = new Propriedade
        {
            Nome = dto.Nome,
            Localizacao = dto.Localizacao,
            LatitudeGraus = dto.LatitudeGraus,
            LongitudeGraus = dto.LongitudeGraus,
            AreaHectares = dto.AreaHectares,
            CulturaPrincipal = dto.CulturaPrincipal,
            NomeProdutor = dto.NomeProdutor,
            DataCadastro = DateTime.UtcNow
        };

        _context.Propriedades.Add(propriedade);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = propriedade.Id }, MapToResponse(propriedade));
    }

    /// <summary>
    /// Atualiza uma propriedade existente.
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(PropriedadeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PropriedadeResponseDto>> Update(int id, [FromBody] PropriedadeRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var propriedade = await _context.Propriedades
            .Include(p => p.Sensores)
            .Include(p => p.Alertas)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (propriedade is null)
            return NotFound(new { message = $"Propriedade com ID {id} não encontrada." });

        propriedade.Nome = dto.Nome;
        propriedade.Localizacao = dto.Localizacao;
        propriedade.LatitudeGraus = dto.LatitudeGraus;
        propriedade.LongitudeGraus = dto.LongitudeGraus;
        propriedade.AreaHectares = dto.AreaHectares;
        propriedade.CulturaPrincipal = dto.CulturaPrincipal;
        propriedade.NomeProdutor = dto.NomeProdutor;

        await _context.SaveChangesAsync();

        return Ok(MapToResponse(propriedade));
    }

    /// <summary>
    /// Remove uma propriedade e todos os dados associados.
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var propriedade = await _context.Propriedades.FindAsync(id);

        if (propriedade is null)
            return NotFound(new { message = $"Propriedade com ID {id} não encontrada." });

        _context.Propriedades.Remove(propriedade);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static PropriedadeResponseDto MapToResponse(Propriedade p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Localizacao = p.Localizacao,
        LatitudeGraus = p.LatitudeGraus,
        LongitudeGraus = p.LongitudeGraus,
        AreaHectares = p.AreaHectares,
        CulturaPrincipal = p.CulturaPrincipal,
        NomeProdutor = p.NomeProdutor,
        DataCadastro = p.DataCadastro,
        TotalSensores = p.Sensores?.Count ?? 0,
        TotalAlertas = p.Alertas?.Count ?? 0
    };
}
