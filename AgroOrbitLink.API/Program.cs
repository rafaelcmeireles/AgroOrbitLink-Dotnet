using AgroOrbitLink.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// ===== BANCO DE DADOS =====
// Usa Oracle se configurado, senão usa SQLite (persistência em arquivo local)
var connectionString = builder.Configuration.GetConnectionString("OracleConnection");
if (!string.IsNullOrEmpty(connectionString))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseOracle(connectionString));
}
else
{
    // SQLite — banco de dados em arquivo local (dados persistem entre reinicializações)
    var dbPath = Path.Combine(AppContext.BaseDirectory, "agroorbitlink.db");
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite($"Data Source={dbPath}"));
}

// ===== CONTROLLERS =====
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// ===== SWAGGER =====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AgroOrbit Link API",
        Version = "v1",
        Description = "API REST para a plataforma AgroOrbit Link — Agricultura de Precisão com dados de Satélite e IoT. " +
                      "Conecta sensores ESP32 no solo com dados orbitais de satélites (NASA/ESA) para irrigação inteligente e alertas preditivos.",
        Contact = new OpenApiContact
        {
            Name = "Equipe Harpi"
        }
    });

    // Habilita XML comments no Swagger
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

// ===== CORS =====
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ===== INICIALIZAÇÃO DO BANCO =====
// Cria as tabelas e aplica o seed data na primeira execução. Em execuções seguintes, os dados já existem no arquivo agroorbitlink.db.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

// ===== PIPELINE =====

// Swagger UI (documentação interativa da API)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AgroOrbit Link API v1");
    c.RoutePrefix = string.Empty; // Swagger na raiz (http://localhost:5181/)
    c.DocumentTitle = "AgroOrbit Link — Swagger";
});

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();