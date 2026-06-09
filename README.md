# AgroOrbit Link - API .NET

**Plataforma de agricultura de precisão com dados de satélite e IoT**

> Projeto desenvolvido para a Global Solution 1 de 2026 - FIAP | Disciplina: Advanced Business Development with .NET

---

## Índice

- [Sobre o Projeto](#-sobre-o-projeto)
- [Arquitetura](#-arquitetura)
- [Diagrama ER (Entidade-Relacionamento)](#-diagrama-er)
- [Tecnologias](#-tecnologias)
- [Como Executar](#-como-executar)
- [Endpoints da API](#-endpoints-da-api)
- [Exemplos de Testes](#-exemplos-de-testes)
- [Migrations](#-migrations)
- [Integrantes](#-integrantes)

---

## Sobre o Projeto

O **AgroOrbit Link** é uma plataforma de agricultura de precisão que conecta a exploração espacial a problemas reais no campo, focando na **economia de água** e na **otimização do plantio**.

### O problema
Pequenos e médios agricultores sofrem com perdas severas por falta de tecnologia para prever microclimas locais e otimizar recursos hídricos.

### A solução
Através de um protótipo com **ESP32 (IoT)**, o sistema monitora em tempo real a **umidade** e a **temperatura do solo** diretamente na propriedade. Esses dados locais são integrados via API a dados orbitais de **satélites meteorológicos da NASA e da ESA**.

Com esse cruzamento de informações, o sistema atua de forma inteligente:
- Se o solo precisar de irrigação, mas os dados de satélite preverem chuva iminente, a **rega automática é bloqueada** para evitar desperdício
- Analisa o histórico climático espacial para emitir **alertas preditivos** (geada, seca, chuva intensa)
- Avisa o produtor sobre o **melhor momento para iniciar o plantio** de cada cultura

### Conexão com ODS da ONU
- **ODS 2** - Fome Zero e Agricultura Sustentável
- **ODS 13** - Ação Contra a Mudança Global do Clima

---

## 🏗️ Arquitetura

O projeto segue o padrão de **Clean Architecture** com separação em 3 camadas:

```
AgroOrbitLink/
├── AgroOrbitLink.API/ → Controllers, DTOs, Program.cs
│   ├── Controllers/
│   │   ├── PropriedadesController.cs
│   │   ├── SensoresController.cs
│   │   ├── LeiturasController.cs
│   │   ├── AlertasController.cs
│   │   └── IrrigacoesController.cs
│   ├── DTOs/
│   │   └── Dtos.cs
│   └── Program.cs
├── AgroOrbitLink.Domain/ → Entidades de domínio
│   └── Entities/
│       ├── Propriedade.cs
│       ├── Sensor.cs
│       ├── LeituraSensor.cs
│       ├── AlertaClimatico.cs
│       └── RegistroIrrigacao.cs
├── AgroOrbitLink.Infrastructure/ → DbContext, Configurações EF
│   └── Data/
│       └── AppDbContext.cs
└── AgroOrbitLink.sln
```

### Diagrama de Arquitetura

```
┌──────────────────────────────────────────────────────────────────────┐
│                        CLIENTE (React Native / Swagger)              │
└────────────────────────────────┬─────────────────────────────────────┘
                                 │ HTTP/REST (JSON)
                                 ▼
┌──────────────────────────────────────────────────────────────────────┐
│                         AgroOrbitLink.API                            │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐                │
│  │ Controllers  │  │    DTOs      │  │  Swagger UI  │                │
│  │ (REST CRUD)  │  │ (Req / Res)  │  │  (Docs)      │                │
│  └──────┬───────┘  └──────────────┘  └──────────────┘                │
└─────────┼────────────────────────────────────────────────────────────┘
          │ Referência
          ▼
┌──────────────────────────────────────────────────────────────────────┐
│                     AgroOrbitLink.Infrastructure                     │
│  ┌──────────────────────────────────────────┐                        │
│  │           AppDbContext (EF Core)          │                       │
│  │  • Fluent API Mappings                    │                       │
│  │  • Seed Data                              │                       │
│  └──────────────────┬───────────────────────┘                        │
└─────────────────────┼────────────────────────────────────────────────┘
                      │
                      ▼
┌──────────────────────────────────────────────────────────────────────┐
│                     AgroOrbitLink.Domain                             │
│  ┌─────────────┐ ┌──────┐ ┌────────────────┐ ┌───────────────────┐   │
│  │ Propriedade │ │Sensor│ │ LeituraSensor  │ │ AlertaClimatico   │   │
│  └─────────────┘ └──────┘ └────────────────┘ └───────────────────┘   │
│  ┌───────────────────┐                                               │
│  │ RegistroIrrigacao │                                               │
│  └───────────────────┘                                               │
└──────────────────────────────────────────────────────────────────────┘
                      │
                      ▼
              ┌───────────────┐
              │  Banco de     │
              │  Dados        │
              │  (Oracle /    │
              │  SQLite)      │
              └───────────────┘
```

---

## Diagrama Entidade-Relacionamento

```
┌─────────────────────┐       ┌─────────────────────┐
│    PROPRIEDADES     │       │       SENSORES      │
├─────────────────────┤       ├─────────────────────┤
│ ID (PK)             │──1:N──│ ID (PK)             │
│ NOME                │       │ PROPRIEDADE_ID (FK) │
│ LOCALIZACAO         │       │ TIPO                │
│ LATITUDE_GRAUS      │       │ MODELO              │
│ LONGITUDE_GRAUS     │       │ STATUS              │
│ AREA_HECTARES       │       │ DATA_INSTALACAO     │
│ CULTURA_PRINCIPAL   │       └─────────┬───────────┘
│ NOME_PRODUTOR       │                 │
│ DATA_CADASTRO       │                 │ 1:N
└─────────┬───────────┘                 ▼
          │              ┌─────────────────────────┐
          │              │    LEITURAS_SENSOR      │
          │              ├─────────────────────────┤
          │              │ ID (PK)                 │
          │              │ SENSOR_ID (FK)          │
          │              │ UMIDADE_SOLO            │
          │              │ TEMPERATURA_AR          │
          │              │ DATA_HORA_LEITURA       │
          │              └─────────────────────────┘
          │
          │ 1:N          ┌─────────────────────────┐
          ├──────────────│   ALERTAS_CLIMATICOS    │
          │              ├─────────────────────────┤
          │              │ ID (PK)                 │
          │              │ PROPRIEDADE_ID (FK)     │
          │              │ TIPO_ALERTA             │
          │              │ DESCRICAO               │
          │              │ FONTE_DADOS             │
          │              │ SEVERIDADE              │
          │              │ DATA_EMISSAO            │
          │              │ LIDO                    │
          │              └─────────────────────────┘
          │
          │ 1:N          ┌─────────────────────────┐
          └──────────────│  REGISTROS_IRRIGACAO    │
                         ├─────────────────────────┤
                         │ ID (PK)                 │
                         │ PROPRIEDADE_ID (FK)     │
                         │ DATA_HORA_INICIO        │
                         │ DATA_HORA_FIM           │
                         │ VOLUME_AGUA_LITROS      │
                         │ ORIGEM                  │
                         │ BLOQUEADA_POR_PREVISAO  │
                         └─────────────────────────┘
```

### Relacionamentos
| Origem | Destino | Tipo | Descrição |
|--------|---------|------|-----------|
| Propriedade | Sensor | 1:N | Uma propriedade possui vários sensores |
| Sensor | LeituraSensor | 1:N | Um sensor gera várias leituras |
| Propriedade | AlertaClimatico | 1:N | Uma propriedade recebe vários alertas |
| Propriedade | RegistroIrrigacao | 1:N | Uma propriedade tem vários registros de irrigação |

---

## Tecnologias

| Tecnologia | Versão | Uso |
|---|---|---|
| .NET | 10.0 | Framework principal |
| ASP.NET Core | 10.0 | API REST |
| Entity Framework Core | 9.0.5 | ORM + Migrations |
| EF Core SQLite | 9.0.5 | Banco de dados local (persistência em arquivo) |
| Oracle.EntityFrameworkCore | 9.23.60 | Provider Oracle (produção) |
| Swashbuckle | 10.2.1 | Swagger / OpenAPI |

---

## Como Executar

### Pré-requisitos
- [.NET SDK 10.0+](https://dotnet.microsoft.com/download)
- Git

### Passos

```bash
# 1. Clone o repositório
git clone https://github.com/seu-usuario/AgroOrbitLink.git
cd AgroOrbitLink

# 2. Restaure os pacotes
dotnet restore

# 3. Execute a aplicação
dotnet run --project AgroOrbitLink.API

# 4. Acesse o Swagger UI
# Abra no navegador: http://localhost:5181
```

> **Nota:** Por padrão, a aplicação usa SQLite, um banco de dados em arquivo local (`agroorbitlink.db`) que já vem com dados de exemplo pré-carregados. Os dados persistem entre reinicializações. Para resetar o banco, basta deletar o arquivo `agroorbitlink.db` e reiniciar a aplicação.
>
> Para usar **Oracle** em produção, configure a connection string no `appsettings.json`:
> ```json
> "ConnectionStrings": {
>   "OracleConnection": "Data Source=localhost:1521/XEPDB1;User Id=seu_usuario;Password=sua_senha;"
> }
> ```

---

## Endpoints da API

### Propriedades (`/api/propriedades`)
| Método | Rota | Descrição |
|--------|------|-----------|
| `GET` | `/api/propriedades` | Lista todas as propriedades |
| `GET` | `/api/propriedades/{id}` | Busca uma propriedade por ID |
| `POST` | `/api/propriedades` | Cria uma nova propriedade |
| `PUT` | `/api/propriedades/{id}` | Atualiza uma propriedade |
| `DELETE` | `/api/propriedades/{id}` | Remove uma propriedade |

### Sensores (`/api/sensores`)
| Método | Rota | Descrição |
|--------|------|-----------|
| `GET` | `/api/sensores` | Lista todos os sensores |
| `GET` | `/api/sensores/{id}` | Busca um sensor por ID |
| `POST` | `/api/sensores` | Cria um novo sensor |
| `PUT` | `/api/sensores/{id}` | Atualiza um sensor |
| `DELETE` | `/api/sensores/{id}` | Remove um sensor |

### Leituras de Sensor (`/api/leituras`)
| Método | Rota | Descrição |
|--------|------|-----------|
| `GET` | `/api/leituras` | Lista todas as leituras |
| `GET` | `/api/leituras/{id}` | Busca uma leitura por ID |
| `POST` | `/api/leituras` | Registra uma nova leitura |
| `DELETE` | `/api/leituras/{id}` | Remove uma leitura |

### Alertas Climáticos (`/api/alertas`)
| Método | Rota | Descrição |
|--------|------|-----------|
| `GET` | `/api/alertas` | Lista todos os alertas |
| `GET` | `/api/alertas/{id}` | Busca alerta por ID |
| `POST` | `/api/alertas` | Cria um novo alerta |
| `PUT` | `/api/alertas/{id}` | Atualiza um alerta |
| `PATCH` | `/api/alertas/{id}/lido` | Marca um alerta como lido |
| `DELETE` | `/api/alertas/{id}` | Remove um alerta |

### Registros de Irrigação (`/api/irrigacoes`)
| Método | Rota | Descrição |
|--------|------|-----------|
| `GET` | `/api/irrigacoes` | Lista todos os registros |
| `GET` | `/api/irrigacoes/{id}` | Busca registro por ID |
| `POST` | `/api/irrigacoes` | Cria um novo registro |
| `PUT` | `/api/irrigacoes/{id}` | Atualiza um registro |
| `DELETE` | `/api/irrigacoes/{id}` | Remove um registro |

---

## Exemplos de Testes

### Criar uma Propriedade (POST)

**Request:**
```http
POST /api/propriedades
Content-Type: application/json

{
  "nome": "Fazenda Teste Orbital",
  "localizacao": "Campinas, SP",
  "latitudeGraus": -22.9064,
  "longitudeGraus": -47.0616,
  "areaHectares": 150.0,
  "culturaPrincipal": "Cana-de-açúcar",
  "nomeProdutor": "João Silva"
}
```

**Response (201 Created):**
```json
{
  "id": 4,
  "nome": "Fazenda Teste Orbital",
  "localizacao": "Campinas, SP",
  "latitudeGraus": -22.9064,
  "longitudeGraus": -47.0616,
  "areaHectares": 150.0,
  "culturaPrincipal": "Cana-de-açúcar",
  "nomeProdutor": "João Silva",
  "dataCadastro": "2026-06-01T03:00:00Z",
  "totalSensores": 0,
  "totalAlertas": 0
}
```

### Cadastrar um Sensor (POST)

**Request:**
```http
POST /api/sensores
Content-Type: application/json

{
  "propriedadeId": 1,
  "tipo": "Umidade",
  "modelo": "SoilMoisture-v3",
  "status": "Ativo"
}
```

**Response (201 Created):**
```json
{
  "id": 7,
  "propriedadeId": 1,
  "nomePropriedade": "Fazenda Sol Nascente",
  "tipo": "Umidade",
  "modelo": "SoilMoisture-v3",
  "status": "Ativo",
  "dataInstalacao": "2026-06-01T03:00:00Z",
  "totalLeituras": 0
}
```

### Registrar Leitura de Sensor (POST)

**Request:**
```http
POST /api/leituras
Content-Type: application/json

{
  "sensorId": 1,
  "umidadeSolo": 45.2,
  "temperaturaAr": 27.8
}
```

### Criar Alerta Climático (POST)

**Request:**
```http
POST /api/alertas
Content-Type: application/json

{
  "propriedadeId": 1,
  "tipoAlerta": "Chuva Intensa",
  "descricao": "Previsão de chuva acima de 100mm nas próximas 24h segundo dados do satélite Copernicus.",
  "fonteDados": "ESA Copernicus",
  "severidade": "Alta"
}
```

### Erro de Validação (400 Bad Request)

**Request inválido:**
```http
POST /api/propriedades
Content-Type: application/json

{
  "nome": "",
  "localizacao": ""
}
```

**Response (400):**
```json
{
  "errors": {
    "Nome": ["O nome da propriedade é obrigatório."],
    "Localizacao": ["A localização é obrigatória."],
    "CulturaPrincipal": ["A cultura principal é obrigatória."],
    "NomeProdutor": ["O nome do produtor é obrigatório."]
  }
}
```

---

## Migrations

O projeto utiliza Entity Framework Core Migrations para versionamento do banco de dados.

### Comandos úteis:

```bash
# Criar uma nova migration
dotnet ef migrations add NomeDaMigration --project AgroOrbitLink.Infrastructure --startup-project AgroOrbitLink.API

# Aplicar migrations pendentes
dotnet ef database update --project AgroOrbitLink.Infrastructure --startup-project AgroOrbitLink.API

# Reverter última migration
dotnet ef migrations remove --project AgroOrbitLink.Infrastructure --startup-project AgroOrbitLink.API
```

> **Nota:** As migrations são geradas automaticamente a partir das configurações Fluent API no `AppDbContext`. O banco SQLite já suporta migrations nativamente. Para ambientes Oracle em produção, basta alterar o provider no `Program.cs`.

### O que são Migrations?
Migrations são uma forma de versionar o schema do banco de dados junto com o código da aplicação. Cada migration representa uma alteração incremental na estrutura do banco (criação de tabelas, adição de colunas, etc.). Isso permite gerenciar mudanças no banco ao longo do tempo de forma controlada e rastreável.

---

## Integrantes

| Nome | RM | Turma |
|--------|------|-----------|
| Ana Clara de Oliveira Nascimento | 561957 | 2TDSR |
| Isis Macedo | 561497 | 2TDSR |
| Henrique Pereira | 565608 | 2TDSR |
| Pedro Mariutti | 75999 | 2TDSR |
| Rafael Carvalho Meireles | 563413 | 2TDSR |

---

## Vídeos

- **Vídeo Demonstração** (máx. 8 min): [https://youtu.be/Vj-wuaSxsKg](#)
- **Vídeo Pitch** (máx. 3 min): [https://youtu.be/blCfsJlqPRc](#)