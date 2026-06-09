using System.ComponentModel.DataAnnotations;

namespace AgroOrbitLink.Domain.Entities;

public class AlertaClimatico
{
    public int Id { get; set; }

    public int PropriedadeId { get; set; }

    [Required(ErrorMessage = "O tipo de alerta é obrigatório.")]
    [StringLength(80)]
    public string TipoAlerta { get; set; } = string.Empty; // "Geada", "Seca", "Chuva Intensa", "Vendaval"

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(500)]
    public string Descricao { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string FonteDados { get; set; } = string.Empty; // "NASA POWER", "ESA Copernicus", "INMET"

    [Required]
    [StringLength(20)]
    public string Severidade { get; set; } = "Media"; // "Baixa", "Media", "Alta", "Critica"

    public DateTime DataEmissao { get; set; } = DateTime.UtcNow;

    public bool Lido { get; set; } = false;

    // Navigation property
    public Propriedade Propriedade { get; set; } = null!;
}
