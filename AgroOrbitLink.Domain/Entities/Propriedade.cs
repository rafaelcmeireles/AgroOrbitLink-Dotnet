using System.ComponentModel.DataAnnotations;

namespace AgroOrbitLink.Domain.Entities;

public class Propriedade
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome da propriedade é obrigatório.")]
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "A localização é obrigatória.")]
    [StringLength(250, ErrorMessage = "A localização deve ter no máximo 250 caracteres.")]
    public string Localizacao { get; set; } = string.Empty;

    [Range(-90, 90, ErrorMessage = "Latitude deve estar entre -90 e 90.")]
    public double LatitudeGraus { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude deve estar entre -180 e 180.")]
    public double LongitudeGraus { get; set; }

    [Range(0.01, 100000, ErrorMessage = "A área deve ser positiva.")]
    public double AreaHectares { get; set; }

    [Required(ErrorMessage = "A cultura principal é obrigatória.")]
    [StringLength(100)]
    public string CulturaPrincipal { get; set; } = string.Empty;

    [Required(ErrorMessage = "O nome do produtor é obrigatório.")]
    [StringLength(200)]
    public string NomeProdutor { get; set; } = string.Empty;

    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Sensor> Sensores { get; set; } = new List<Sensor>();
    public ICollection<AlertaClimatico> Alertas { get; set; } = new List<AlertaClimatico>();
    public ICollection<RegistroIrrigacao> Irrigacoes { get; set; } = new List<RegistroIrrigacao>();
}
