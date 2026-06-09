using AgroOrbitLink.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgroOrbitLink.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Propriedade> Propriedades => Set<Propriedade>();
    public DbSet<Sensor> Sensores => Set<Sensor>();
    public DbSet<LeituraSensor> LeiturasSensor => Set<LeituraSensor>();
    public DbSet<AlertaClimatico> AlertasClimaticos => Set<AlertaClimatico>();
    public DbSet<RegistroIrrigacao> RegistrosIrrigacao => Set<RegistroIrrigacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== PROPRIEDADE =====
        modelBuilder.Entity<Propriedade>(entity =>
        {
            entity.ToTable("PROPRIEDADES");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
            entity.Property(e => e.Nome).HasColumnName("NOME").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Localizacao).HasColumnName("LOCALIZACAO").HasMaxLength(250).IsRequired();
            entity.Property(e => e.LatitudeGraus).HasColumnName("LATITUDE_GRAUS");
            entity.Property(e => e.LongitudeGraus).HasColumnName("LONGITUDE_GRAUS");
            entity.Property(e => e.AreaHectares).HasColumnName("AREA_HECTARES");
            entity.Property(e => e.CulturaPrincipal).HasColumnName("CULTURA_PRINCIPAL").HasMaxLength(100).IsRequired();
            entity.Property(e => e.NomeProdutor).HasColumnName("NOME_PRODUTOR").HasMaxLength(200).IsRequired();
            entity.Property(e => e.DataCadastro).HasColumnName("DATA_CADASTRO");
        });

        // ===== SENSOR =====
        modelBuilder.Entity<Sensor>(entity =>
        {
            entity.ToTable("SENSORES");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
            entity.Property(e => e.PropriedadeId).HasColumnName("PROPRIEDADE_ID");
            entity.Property(e => e.Tipo).HasColumnName("TIPO").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Modelo).HasColumnName("MODELO").HasMaxLength(100).IsRequired();
            entity.Property(e => e.Status).HasColumnName("STATUS").HasMaxLength(30).IsRequired();
            entity.Property(e => e.DataInstalacao).HasColumnName("DATA_INSTALACAO");

            entity.HasOne(e => e.Propriedade)
                  .WithMany(p => p.Sensores)
                  .HasForeignKey(e => e.PropriedadeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ===== LEITURA SENSOR =====
        modelBuilder.Entity<LeituraSensor>(entity =>
        {
            entity.ToTable("LEITURAS_SENSOR");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
            entity.Property(e => e.SensorId).HasColumnName("SENSOR_ID");
            entity.Property(e => e.UmidadeSolo).HasColumnName("UMIDADE_SOLO");
            entity.Property(e => e.TemperaturaAr).HasColumnName("TEMPERATURA_AR");
            entity.Property(e => e.DataHoraLeitura).HasColumnName("DATA_HORA_LEITURA");

            entity.HasOne(e => e.Sensor)
                  .WithMany(s => s.Leituras)
                  .HasForeignKey(e => e.SensorId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ===== ALERTA CLIMATICO =====
        modelBuilder.Entity<AlertaClimatico>(entity =>
        {
            entity.ToTable("ALERTAS_CLIMATICOS");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
            entity.Property(e => e.PropriedadeId).HasColumnName("PROPRIEDADE_ID");
            entity.Property(e => e.TipoAlerta).HasColumnName("TIPO_ALERTA").HasMaxLength(80).IsRequired();
            entity.Property(e => e.Descricao).HasColumnName("DESCRICAO").HasMaxLength(500).IsRequired();
            entity.Property(e => e.FonteDados).HasColumnName("FONTE_DADOS").HasMaxLength(80).IsRequired();
            entity.Property(e => e.Severidade).HasColumnName("SEVERIDADE").HasMaxLength(20).IsRequired();
            entity.Property(e => e.DataEmissao).HasColumnName("DATA_EMISSAO");
            entity.Property(e => e.Lido).HasColumnName("LIDO");

            entity.HasOne(e => e.Propriedade)
                  .WithMany(p => p.Alertas)
                  .HasForeignKey(e => e.PropriedadeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ===== REGISTRO IRRIGACAO =====
        modelBuilder.Entity<RegistroIrrigacao>(entity =>
        {
            entity.ToTable("REGISTROS_IRRIGACAO");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
            entity.Property(e => e.PropriedadeId).HasColumnName("PROPRIEDADE_ID");
            entity.Property(e => e.DataHoraInicio).HasColumnName("DATA_HORA_INICIO");
            entity.Property(e => e.DataHoraFim).HasColumnName("DATA_HORA_FIM");
            entity.Property(e => e.VolumeAguaLitros).HasColumnName("VOLUME_AGUA_LITROS");
            entity.Property(e => e.Origem).HasColumnName("ORIGEM").HasMaxLength(50).IsRequired();
            entity.Property(e => e.BloqueadaPorPrevisao).HasColumnName("BLOQUEADA_POR_PREVISAO");

            entity.HasOne(e => e.Propriedade)
                  .WithMany(p => p.Irrigacoes)
                  .HasForeignKey(e => e.PropriedadeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ===== SEED DATA =====
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Propriedades
        modelBuilder.Entity<Propriedade>().HasData(
            new Propriedade
            {
                Id = 1,
                Nome = "Fazenda Sol Nascente",
                Localizacao = "Ribeirão Preto, SP",
                LatitudeGraus = -21.1767,
                LongitudeGraus = -47.8208,
                AreaHectares = 350.5,
                CulturaPrincipal = "Soja",
                NomeProdutor = "Carlos Mendes",
                DataCadastro = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new Propriedade
            {
                Id = 2,
                Nome = "Sítio Água Viva",
                Localizacao = "Piracicaba, SP",
                LatitudeGraus = -22.7338,
                LongitudeGraus = -47.6476,
                AreaHectares = 85.0,
                CulturaPrincipal = "Milho",
                NomeProdutor = "Ana Souza",
                DataCadastro = new DateTime(2025, 3, 20, 0, 0, 0, DateTimeKind.Utc)
            },
            new Propriedade
            {
                Id = 3,
                Nome = "Fazenda Esperança",
                Localizacao = "Londrina, PR",
                LatitudeGraus = -23.3045,
                LongitudeGraus = -51.1696,
                AreaHectares = 720.0,
                CulturaPrincipal = "Café",
                NomeProdutor = "Roberto Lima",
                DataCadastro = new DateTime(2025, 6, 10, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        // Sensores
        modelBuilder.Entity<Sensor>().HasData(
            new Sensor { Id = 1, PropriedadeId = 1, Tipo = "Umidade", Modelo = "SoilMoisture-v2", Status = "Ativo", DataInstalacao = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Sensor { Id = 2, PropriedadeId = 1, Tipo = "Temperatura", Modelo = "DHT22", Status = "Ativo", DataInstalacao = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Sensor { Id = 3, PropriedadeId = 2, Tipo = "Umidade", Modelo = "SoilMoisture-v3", Status = "Ativo", DataInstalacao = new DateTime(2025, 4, 5, 0, 0, 0, DateTimeKind.Utc) },
            new Sensor { Id = 4, PropriedadeId = 2, Tipo = "Temperatura", Modelo = "DHT22", Status = "Manutencao", DataInstalacao = new DateTime(2025, 4, 5, 0, 0, 0, DateTimeKind.Utc) },
            new Sensor { Id = 5, PropriedadeId = 3, Tipo = "Umidade", Modelo = "SoilMoisture-v2", Status = "Ativo", DataInstalacao = new DateTime(2025, 7, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Sensor { Id = 6, PropriedadeId = 3, Tipo = "pH", Modelo = "pHSensor-Pro", Status = "Ativo", DataInstalacao = new DateTime(2025, 7, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // Leituras de Sensor
        modelBuilder.Entity<LeituraSensor>().HasData(
            new LeituraSensor { Id = 1, SensorId = 1, UmidadeSolo = 42.5, TemperaturaAr = 28.3, DataHoraLeitura = new DateTime(2026, 5, 28, 8, 0, 0, DateTimeKind.Utc) },
            new LeituraSensor { Id = 2, SensorId = 1, UmidadeSolo = 38.1, TemperaturaAr = 31.0, DataHoraLeitura = new DateTime(2026, 5, 28, 12, 0, 0, DateTimeKind.Utc) },
            new LeituraSensor { Id = 3, SensorId = 2, UmidadeSolo = 55.0, TemperaturaAr = 26.5, DataHoraLeitura = new DateTime(2026, 5, 28, 8, 0, 0, DateTimeKind.Utc) },
            new LeituraSensor { Id = 4, SensorId = 3, UmidadeSolo = 60.2, TemperaturaAr = 24.1, DataHoraLeitura = new DateTime(2026, 5, 28, 9, 0, 0, DateTimeKind.Utc) },
            new LeituraSensor { Id = 5, SensorId = 5, UmidadeSolo = 35.8, TemperaturaAr = 22.7, DataHoraLeitura = new DateTime(2026, 5, 28, 10, 0, 0, DateTimeKind.Utc) }
        );

        // Alertas Climáticos
        modelBuilder.Entity<AlertaClimatico>().HasData(
            new AlertaClimatico { Id = 1, PropriedadeId = 1, TipoAlerta = "Geada", Descricao = "Risco de geada nas próximas 48h — temperatura mínima prevista de -1°C.", FonteDados = "NASA POWER", Severidade = "Alta", DataEmissao = new DateTime(2026, 5, 27, 14, 0, 0, DateTimeKind.Utc), Lido = false },
            new AlertaClimatico { Id = 2, PropriedadeId = 2, TipoAlerta = "Chuva Intensa", Descricao = "Previsão de chuva acima de 80mm para as próximas 24h.", FonteDados = "ESA Copernicus", Severidade = "Media", DataEmissao = new DateTime(2026, 5, 28, 6, 0, 0, DateTimeKind.Utc), Lido = true },
            new AlertaClimatico { Id = 3, PropriedadeId = 3, TipoAlerta = "Seca Prolongada", Descricao = "Índice de precipitação abaixo da média nos últimos 30 dias.", FonteDados = "NASA POWER", Severidade = "Alta", DataEmissao = new DateTime(2026, 5, 26, 10, 0, 0, DateTimeKind.Utc), Lido = false }
        );

        // Registros de Irrigação
        modelBuilder.Entity<RegistroIrrigacao>().HasData(
            new RegistroIrrigacao { Id = 1, PropriedadeId = 1, DataHoraInicio = new DateTime(2026, 5, 27, 6, 0, 0, DateTimeKind.Utc), DataHoraFim = new DateTime(2026, 5, 27, 8, 0, 0, DateTimeKind.Utc), VolumeAguaLitros = 15000, Origem = "Automatica", BloqueadaPorPrevisao = false },
            new RegistroIrrigacao { Id = 2, PropriedadeId = 2, DataHoraInicio = new DateTime(2026, 5, 28, 7, 0, 0, DateTimeKind.Utc), DataHoraFim = null, VolumeAguaLitros = 0, Origem = "Automatica", BloqueadaPorPrevisao = true },
            new RegistroIrrigacao { Id = 3, PropriedadeId = 3, DataHoraInicio = new DateTime(2026, 5, 28, 5, 0, 0, DateTimeKind.Utc), DataHoraFim = new DateTime(2026, 5, 28, 9, 0, 0, DateTimeKind.Utc), VolumeAguaLitros = 45000, Origem = "Manual", BloqueadaPorPrevisao = false }
        );
    }
}
