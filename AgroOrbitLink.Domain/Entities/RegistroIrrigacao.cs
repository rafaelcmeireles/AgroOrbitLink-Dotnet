using System.ComponentModel.DataAnnotations;

namespace AgroOrbitLink.Domain.Entities;

public class RegistroIrrigacao
{
    public int Id { get; set; }

    public int PropriedadeId { get; set; }

    public DateTime DataHoraInicio { get; set; }

    public DateTime? DataHoraFim { get; set; }

    [Range(0, 1000000, ErrorMessage = "Volume de água deve ser positivo.")]
    public double VolumeAguaLitros { get; set; }

    [Required]
    [StringLength(50)]
    public string Origem { get; set; } = "Automatica"; // "Automatica", "Manual"

    public bool BloqueadaPorPrevisao { get; set; } = false;

    // Navigation property
    public Propriedade Propriedade { get; set; } = null!;
}
