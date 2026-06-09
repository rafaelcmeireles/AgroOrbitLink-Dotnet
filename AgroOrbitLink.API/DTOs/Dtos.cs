using System.ComponentModel.DataAnnotations;

namespace AgroOrbitLink.API.DTOs;

// ===== PROPRIEDADE =====
public record PropriedadeRequestDto
{
    [Required(ErrorMessage = "O nome da propriedade é obrigatório.")]
    [StringLength(150)]
    public string Nome { get; init; } = string.Empty;

    [Required(ErrorMessage = "A localização é obrigatória.")]
    [StringLength(250)]
    public string Localizacao { get; init; } = string.Empty;

    [Range(-90, 90)]
    public double LatitudeGraus { get; init; }

    [Range(-180, 180)]
    public double LongitudeGraus { get; init; }

    [Range(0.01, 100000)]
    public double AreaHectares { get; init; }

    [Required(ErrorMessage = "A cultura principal é obrigatória.")]
    [StringLength(100)]
    public string CulturaPrincipal { get; init; } = string.Empty;

    [Required(ErrorMessage = "O nome do produtor é obrigatório.")]
    [StringLength(200)]
    public string NomeProdutor { get; init; } = string.Empty;
}

public record PropriedadeResponseDto
{
    public int Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Localizacao { get; init; } = string.Empty;
    public double LatitudeGraus { get; init; }
    public double LongitudeGraus { get; init; }
    public double AreaHectares { get; init; }
    public string CulturaPrincipal { get; init; } = string.Empty;
    public string NomeProdutor { get; init; } = string.Empty;
    public DateTime DataCadastro { get; init; }
    public int TotalSensores { get; init; }
    public int TotalAlertas { get; init; }
}

// ===== SENSOR =====
public record SensorRequestDto
{
    [Required]
    public int PropriedadeId { get; init; }

    [Required(ErrorMessage = "O tipo do sensor é obrigatório.")]
    [StringLength(50)]
    public string Tipo { get; init; } = string.Empty;

    [Required(ErrorMessage = "O modelo do sensor é obrigatório.")]
    [StringLength(100)]
    public string Modelo { get; init; } = string.Empty;

    [StringLength(30)]
    public string Status { get; init; } = "Ativo";
}

public record SensorResponseDto
{
    public int Id { get; init; }
    public int PropriedadeId { get; init; }
    public string NomePropriedade { get; init; } = string.Empty;
    public string Tipo { get; init; } = string.Empty;
    public string Modelo { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public DateTime DataInstalacao { get; init; }
    public int TotalLeituras { get; init; }
}

// ===== LEITURA SENSOR =====
public record LeituraSensorRequestDto
{
    [Required]
    public int SensorId { get; init; }

    [Range(0, 100)]
    public double UmidadeSolo { get; init; }

    [Range(-50, 70)]
    public double TemperaturaAr { get; init; }
}

public record LeituraSensorResponseDto
{
    public int Id { get; init; }
    public int SensorId { get; init; }
    public string TipoSensor { get; init; } = string.Empty;
    public double UmidadeSolo { get; init; }
    public double TemperaturaAr { get; init; }
    public DateTime DataHoraLeitura { get; init; }
}

// ===== ALERTA CLIMATICO =====
public record AlertaClimaticoRequestDto
{
    [Required]
    public int PropriedadeId { get; init; }

    [Required(ErrorMessage = "O tipo de alerta é obrigatório.")]
    [StringLength(80)]
    public string TipoAlerta { get; init; } = string.Empty;

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(500)]
    public string Descricao { get; init; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string FonteDados { get; init; } = string.Empty;

    [StringLength(20)]
    public string Severidade { get; init; } = "Media";
}

public record AlertaClimaticoResponseDto
{
    public int Id { get; init; }
    public int PropriedadeId { get; init; }
    public string NomePropriedade { get; init; } = string.Empty;
    public string TipoAlerta { get; init; } = string.Empty;
    public string Descricao { get; init; } = string.Empty;
    public string FonteDados { get; init; } = string.Empty;
    public string Severidade { get; init; } = string.Empty;
    public DateTime DataEmissao { get; init; }
    public bool Lido { get; init; }
}

// ===== REGISTRO IRRIGACAO =====
public record RegistroIrrigacaoRequestDto
{
    [Required]
    public int PropriedadeId { get; init; }

    public DateTime DataHoraInicio { get; init; }

    public DateTime? DataHoraFim { get; init; }

    [Range(0, 1000000)]
    public double VolumeAguaLitros { get; init; }

    [StringLength(50)]
    public string Origem { get; init; } = "Automatica";

    public bool BloqueadaPorPrevisao { get; init; } = false;
}

public record RegistroIrrigacaoResponseDto
{
    public int Id { get; init; }
    public int PropriedadeId { get; init; }
    public string NomePropriedade { get; init; } = string.Empty;
    public DateTime DataHoraInicio { get; init; }
    public DateTime? DataHoraFim { get; init; }
    public double VolumeAguaLitros { get; init; }
    public string Origem { get; init; } = string.Empty;
    public bool BloqueadaPorPrevisao { get; init; }
}
