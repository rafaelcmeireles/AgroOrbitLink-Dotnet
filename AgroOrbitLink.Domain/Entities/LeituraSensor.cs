using System.ComponentModel.DataAnnotations;

namespace AgroOrbitLink.Domain.Entities;

public class LeituraSensor
{
    public int Id { get; set; }

    public int SensorId { get; set; }

    [Range(0, 100, ErrorMessage = "Umidade do solo deve estar entre 0% e 100%.")]
    public double UmidadeSolo { get; set; }

    [Range(-50, 70, ErrorMessage = "Temperatura deve estar entre -50°C e 70°C.")]
    public double TemperaturaAr { get; set; }

    public DateTime DataHoraLeitura { get; set; } = DateTime.UtcNow;

    // Navigation property
    public Sensor Sensor { get; set; } = null!;
}
