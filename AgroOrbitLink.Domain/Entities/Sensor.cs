using System.ComponentModel.DataAnnotations;

namespace AgroOrbitLink.Domain.Entities;

public class Sensor
{
    public int Id { get; set; }

    public int PropriedadeId { get; set; }

    [Required(ErrorMessage = "O tipo do sensor é obrigatório.")]
    [StringLength(50, ErrorMessage = "O tipo deve ter no máximo 50 caracteres.")]
    public string Tipo { get; set; } = string.Empty; // Ex: "Umidade", "Temperatura", "pH"

    [Required(ErrorMessage = "O modelo do sensor é obrigatório.")]
    [StringLength(100)]
    public string Modelo { get; set; } = string.Empty; // Ex: "DHT22", "SoilMoisture-v2"

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Ativo"; // "Ativo", "Inativo", "Manutencao"

    public DateTime DataInstalacao { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Propriedade Propriedade { get; set; } = null!;
    public ICollection<LeituraSensor> Leituras { get; set; } = new List<LeituraSensor>();
}
