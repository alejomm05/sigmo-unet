# SIGMO-UNET — Fase 1

**Sistema Integral de Gestión y Mantenimiento del Ordeño**  
Universidad Nacional Experimental del Táchira (UNET)

Implementación de la **Fase 1** con Arquitectura Onion sobre **.NET 10 / C# 14**, EF Core 10 + PostgreSQL, y una SPA desacoplada en **React 18 + Vite + Tailwind CSS**.

Incluye el núcleo del dominio de ordeño, aislamiento **multi-tenant** por finca, soft delete, excepciones de dominio específicas y manejo global de errores bajo el estándar **RFC 7807** (`application/problem+json`).

---

## Datos del proyecto

| | |
|---|---|
| **Autor** | Douglas Alejandro Aliendres Moreno (C.I. V-31.123.065) |
| **Universidad** | UNET — Universidad Nacional Experimental del Táchira |
| **Facilitador** | M.Sc. Ing. Gabriel Alexis Ramírez Sánchez |
| **Arquitectura** | Onion Architecture (4 capas + frontend desacoplado) |
| **Backend** | .NET 10 (C# 14), ASP.NET Core Web API |
| **ORM** | Entity Framework Core 10 |
| **Base de datos** | PostgreSQL 15+ (Docker usa PostgreSQL 16) |
| **Frontend** | React 18 + Vite 5 + TypeScript + Tailwind CSS 3 |
| **Pruebas** | xUnit + Moq |
| **Contenedores** | Docker + Docker Compose |

---

## Estructura

```text
sigmo-unet/
│
├── src/
│   ├── SIGMO.Core.Domain/                    # Capa 1: núcleo puro, sin dependencias
│   │   ├── Entities/
│   │   │   ├── BaseEntity.cs                 # Id, FarmId, auditoría y soft delete
│   │   │   ├── ITenantEntity.cs
│   │   │   ├── Farm.cs
│   │   │   ├── User.cs
│   │   │   ├── Cow.cs
│   │   │   ├── Batch.cs
│   │   │   ├── Paddock.cs
│   │   │   ├── MilkingRecord.cs
│   │   │   ├── Supply.cs
│   │   │   └── MaintenanceRoutine.cs
│   │   ├── Enums/
│   │   │   ├── MilkingSystemType.cs
│   │   │   ├── MilkingShift.cs
│   │   │   ├── UserRole.cs
│   │   │   └── PaddockStatus.cs
│   │   └── Exceptions/
│   │       ├── DomainException.cs
│   │       ├── SanitaryWithholdException.cs
│   │       └── InsufficientStockException.cs
│   │
│   ├── SIGMO.Core.Application/               # Capa 2: casos de uso
│   │   ├── DTOs/
│   │   ├── Interfaces/                       # Puertos: repositorios, UoW, tenant, hasher
│   │   ├── Services/
│   │   └── Validators/                       # FluentValidation
│   │
│   ├── SIGMO.Infrastructure.Persistence/     # Capa 3: EF Core + PostgreSQL
│   │   ├── Context/                          # DbContext multi-tenant + soft delete
│   │   ├── Configurations/
│   │   ├── Repositories/
│   │   ├── Seed/                             # Datos iniciales idempotentes
│   │   ├── Security/                         # PBKDF2
│   │   └── Migrations/                       # InitialCreate
│   │
│   ├── SIGMO.Presentation.API/               # Capa 4: API REST
│   │   ├── Controllers/
│   │   │   ├── DiagnosticsController.cs
│   │   │   ├── FarmsController.cs
│   │   │   ├── CowsController.cs
│   │   │   ├── MilkingController.cs
│   │   │   └── SuppliesController.cs
│   │   ├── Middlewares/ExceptionMiddleware.cs
│   │   ├── Tenancy/HttpTenantProvider.cs
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   └── Dockerfile
│   │
│   └── SIGMO.Tests.Unit/                     # xUnit + Moq
│       ├── Domain/
│       ├── Services/
│       └── Middlewares/
│
├── SIGMO.sln
├── docker-compose.yml
├── Directory.Build.props
├── global.json
├── .env.example
├── .gitignore
├── README.md
└── LICENSE
```

### Dirección de dependencias

```text
Presentation.API ──► Application ──► Domain
        │                  ▲
        └──► Infrastructure.Persistence ──► Application
```

- `Domain` no referencia ningún otro proyecto.
- `Application` solo depende de `Domain` y declara los puertos.
- `Infrastructure.Persistence` implementa los puertos con EF Core/Npgsql.
- `Presentation.API` compone todo mediante inyección de dependencias.

---

## Reglas de negocio implementadas

### 1. Aislamiento multi-tenant

Todas las entidades heredan de `BaseEntity`, que implementa `ITenantEntity`:

```csharp
public abstract class BaseEntity : ITenantEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FarmId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}
```

El `ApplicationDbContext` aplica dos filtros globales a todas las entidades:

1. Solo registros de la finca actual (`FarmId == CurrentFarmId`).
2. Solo registros no eliminados lógicamente (`IsDeleted == false`).

El tenant se resuelve desde el header `X-Farm-Id`; si no viene, se usa `Tenant:DefaultFarmId`.

### 2. Retiro antibiótico

Al registrar leche de una vaca con `IsMilkWithheld = true`, el dominio lanza `SanitaryWithholdException` (HTTP **400**):

> La vaca con arete '{earTag}' está en periodo de retiro por antibióticos (IsMilkWithheld = true). No se puede mezclar su leche al tanque.

### 3. Stock insuficiente

Al intentar descontar más cantidad que `CurrentStock`, el dominio lanza `InsufficientStockException` (HTTP **400**):

> Stock insuficiente de '{supplyName}'. Solicitado: {requested}, disponible: {available}.

### 4. Soft delete y auditoría

- Las entidades eliminadas se marcan con `IsDeleted = true` y `DeletedAt`.
- `CreatedAt` y `FarmId` se completan automáticamente al guardar si no vienen definidos.

---

## Manejo de errores RFC 7807

`ExceptionMiddleware` captura todas las excepciones y devuelve `application/problem+json`:

```json
{
  "type": "https://sigmo.unet.edu.ve/errors/sanitary-withhold",
  "title": "Retiro sanitario de leche activo",
  "status": 400,
  "detail": "La vaca con arete 'V-002' está en periodo de retiro por antibióticos (IsMilkWithheld = true). No se puede mezclar su leche al tanque.",
  "instance": "/api/milking",
  "traceId": "0HNQ..."
}
```

| Excepción | HTTP | `type` |
|---|---|---|
| `SanitaryWithholdException` | 400 | `sanitary-withhold` |
| `InsufficientStockException` | 400 | `insufficient-stock` |
| `ValidationException` (FluentValidation) | 400 | `validation-error` |
| `DomainException` | 400 | `domain-error` |
| `KeyNotFoundException` | 404 | `not-found` |
| `InvalidOperationException` | 400 | `invalid-operation` |
| Excepción no controlada | 500 | `internal-error` |

> En errores 500 **nunca** se expone el stack trace ni el mensaje interno.

Las validaciones de FluentValidation agregan la extensión `errors` con el detalle por campo.

---

## Requisitos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 18+](https://nodejs.org/) y npm
- [Docker](https://www.docker.com/) + Docker Compose (opción recomendada)
- Opcional: `dotnet-ef` 10 (`dotnet tool install --global dotnet-ef --version 10.0.15`)

---

## Inicio rápido con Docker

```bash
cp .env.example .env
docker compose up --build
```

| Servicio | URL |
|---|---|
| Frontend | http://localhost:3000 |
| API | http://localhost:8080 |
| Swagger | http://localhost:8080/swagger |
| Health check | http://localhost:8080/health |
| PostgreSQL | `localhost:5432` |

Al arrancar, la API aplica la migración inicial y siembra datos de demostración:

- Finca **La Esperanza** (`11111111-1111-1111-1111-111111111111`).
- Usuario administrador `admin@sigmo.unet.edu.ve` / `Sigmo123!`.
- Vacas `V-001` (apta) y `V-002` (en retiro antibiótico).
- Lote, potrero, insumos y una rutina de mantenimiento.

Para detener:

```bash
docker compose down       # conserva los datos
docker compose down -v    # elimina también el volumen de PostgreSQL
```

---

## Desarrollo local

### 1. Base de datos

```bash
docker compose up -d db
```

O usa una instancia local y ajusta `ConnectionStrings:Default` en
`src/SIGMO.Presentation.API/appsettings.Development.json`.

### 2. Backend

```bash
dotnet restore SIGMO.sln
dotnet build SIGMO.sln
dotnet run --project src/SIGMO.Presentation.API
```

- API: `http://localhost:5080`
- Swagger: `http://localhost:5080/swagger`
- Health: `http://localhost:5080/health`

En `Development` se aplica la migración y el seed automáticamente.

### 3. Frontend

```bash
cd src/sigmo-web-frontend
npm install
npm run dev
```

- Frontend: `http://localhost:5173`
- Vite hace proxy de `/api`, `/health` y `/swagger` hacia `http://localhost:5080`.

---

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/health` | Health check |
| `GET` | `/api/diagnostics/health` | Diagnóstico con tenant y framework |
| `GET` | `/api/farms/current` | Finca resuelta desde el tenant |
| `GET` | `/api/cows` | Lista las vacas de la finca |
| `GET` | `/api/cows/{id}` | Obtiene una vaca |
| `POST` | `/api/cows` | Registra una vaca |
| `PATCH` | `/api/cows/{id}/withholding` | Activa/finaliza retiro sanitario |
| `GET` | `/api/milking` | Lista los ordeños |
| `POST` | `/api/milking` | Registra un ordeño (valida retiro) |
| `GET` | `/api/supplies` | Lista los insumos |
| `GET` | `/api/supplies/{id}` | Obtiene un insumo |
| `POST` | `/api/supplies/{id}/consume` | Descuenta stock (valida disponibilidad) |

### Ejemplos

Registrar un ordeño válido:

```bash
curl -X POST http://localhost:5080/api/milking \
  -H "Content-Type: application/json" \
  -d '{
    "cowId": "55555555-5555-5555-5555-555555555555",
    "shift": "Morning",
    "systemType": "Mechanical",
    "liters": 12.5,
    "notes": "Sin novedades"
  }'
```

Intentar ordeñar la vaca en retiro (`V-002`) devuelve **400** con `sanitary-withhold`:

```bash
curl -i -X POST http://localhost:5080/api/milking \
  -H "Content-Type: application/json" \
  -d '{
    "cowId": "66666666-6666-6666-6666-666666666666",
    "shift": "Morning",
    "systemType": "Mechanical",
    "liters": 10
  }'
```

Descontar más stock del disponible devuelve **400** con `insufficient-stock`:

```bash
curl -i -X POST http://localhost:5080/api/supplies/77777777-7777-7777-7777-777777777777/consume \
  -H "Content-Type: application/json" \
  -d '{ "quantity": 150 }'
```

Usar otra finca (aislamiento multi-tenant):

```bash
curl http://localhost:5080/api/cows \
  -H "X-Farm-Id: aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"
# []
```

---

## Pruebas

```bash
dotnet test SIGMO.sln
```

Estado actual: **19 pruebas, 19 correctas**. Cubren:

- `SanitaryWithholdException` con el mensaje exacto y sin guardar el registro.
- `InsufficientStockException` con el mensaje exacto y sin persistir cambios.
- `MilkingRecord.Register` con vaca sana, litros inválidos y fechas futuras.
- `Supply.Consume` con stock suficiente, insuficiente y cantidades no positivas.
- `MilkingService` y `SupplyService` con Moq (404, persistencia, etc.).
- `ExceptionMiddleware` para RFC 7807, `errors` de validación y ocultamiento del detalle en 500.

Con cobertura:

```bash
dotnet test SIGMO.sln --collect:"XPlat Code Coverage"
```

---

## Migraciones

La migración `InitialCreate` ya está incluida. Para crear una nueva:

```bash
dotnet ef migrations add NombreDeLaMigracion \
  --project src/SIGMO.Infrastructure.Persistence \
  --output-dir Migrations

dotnet ef database update \
  --project src/SIGMO.Infrastructure.Persistence
```

`DesignTimeDbContextFactory` permite ejecutar las herramientas sin levantar la API.

---

## Variables de entorno

Están documentadas en [`.env.example`](.env.example):

| Variable | Descripción | Valor por defecto |
|---|---|---|
| `POSTGRES_DB` | Nombre de la base de datos | `sigmo` |
| `POSTGRES_USER` | Usuario de PostgreSQL | `sigmo` |
| `POSTGRES_PASSWORD` | Contraseña de PostgreSQL | `sigmo` |
| `POSTGRES_PORT` | Puerto expuesto de PostgreSQL | `5432` |
| `API_PORT` | Puerto expuesto de la API | `8080` |
| `FRONTEND_PORT` | Puerto expuesto del frontend | `3000` |
| `ASPNETCORE_ENVIRONMENT` | Entorno de ASP.NET Core | `Development` |
| `ConnectionStrings__Default` | Cadena de conexión (Compose la construye desde `POSTGRES_*`) | `Host=db;...` |
| `Database__AutoMigrate` | Aplica migraciones al arrancar | `true` |
| `Seed__Enabled` | Siembra datos de demostración | `true` |
| `Tenant__DefaultFarmId` | Finca por defecto | `11111111-...` |

> En producción cambia las credenciales por defecto y no versiones el archivo `.env`.

---

## Decisiones de diseño

- **Dominio rico:** las reglas críticas (retiro antibiótico y stock) viven en las entidades, no en los controladores.
- **Puertos y adaptadores:** la capa Application no conoce EF Core; Infrastructure implementa las interfaces.
- **Multi-tenant por filtro global:** evita fugas de datos entre fincas incluso si se olvida filtrar en una consulta.
- **Soft delete transparente:** el `DbContext` convierte `Deleted` en actualización de `IsDeleted`/`DeletedAt`.
- **Errores homogéneos:** todas las respuestas de error usan RFC 7807.
- **Contraseñas:** PBKDF2-SHA256 con 100 000 iteraciones y salt aleatorio.
- **Migración y seed automáticos:** controlados por configuración para facilitar la demostración.
- **Frontend desacoplado:** consume la API por rutas relativas; Vite/Nginx resuelven el proxy.

---

## Licencia

Distribuido bajo la licencia MIT. Consulta [`LICENSE`](LICENSE).
