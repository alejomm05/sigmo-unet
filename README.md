#  SIGMO-UNET

### Sistema Integral de Gestión y Mantenimiento del Ordeño

> Plataforma web empresarial para la automatización de la gestión operativa, sanitaria y de mantenimiento del ordeño en fincas ganaderas.

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet)
![C# 14](https://img.shields.io/badge/C%23-14-239120?style=flat-square&logo=csharp)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-15-4169E1?style=flat-square&logo=postgresql)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=flat-square&logo=docker)
![React](https://img.shields.io/badge/React-18-61DAFB?style=flat-square&logo=react)
![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)

---

## 📋 Información Académica

| Campo | Detalle |
|-------|---------|
| **Asignatura** | Desarrollo de Aplicaciones Web (0423807T) |
| **Autor** | Douglas Alejandro Aliendres Moreno |
| **Cédula** | V-31.123.065 |
| **Facilitador** | M.Sc. Ing. Gabriel Alexis Ramírez Sánchez |
| **Universidad** | Universidad Nacional Experimental del Táchira (UNET) |
| **Período** | Septiembre - Diciembre 2026 |

---

##  Problema y Solución

###  Problema
Las fincas ganaderas del Táchira operan con métodos manuales (cuadernos, pizarras, hojas sueltas), generando:
- Pérdida de datos históricos de producción
- Olvido de rutinas críticas (vacunas, sal, limpieza)
- Falta de trazabilidad sanitaria
- Rotación ineficiente de potreros

###  Solución
API REST empresarial que automatiza:
- Registro digital de litros (por lote + opcional por vaca)
- Alertas automáticas (sal 48h, limpieza 15d, tanques 30d)
- Control de inventario con alertas de stock mínimo
- Rotación automática de potreros
- Trazabilidad sanitaria con bloqueo por retiro antibiótico
- Seguridad stateless con JWT y RBAC

---

## 🏗️ Arquitectura Onion (4 Capas)
┌─────────────────────────────────────────────────┐
│          Frontend (React 18 + Vite)             │
└────────────────────┬────────────────────────────┘
                     │ REST API
┌────────────────────▼────────────────────────────┐
│         Presentation.API (.NET 10)              │
│   Controllers · Middleware RFC 7807 · JWT/RBAC  │
├─────────────────────────────────────────────────┤
│           Core.Application                      │
│   Services · DTOs · FluentValidation · Ports    │
├─────────────────────────────────────────────────┤
│             Core.Domain                         │
│   Entities · Enums · Domain Exceptions          │
├─────────────────────────────────────────────────┤
│        Infrastructure.Persistence               │
│   EF Core 10 · PostgreSQL 15 · Repositories     │
└─────────────────────────────────────────────────┘

---

## 📦 Fases Implementadas

### ✅ Fase 1: Arquitectura Onion y Resiliencia RFC 7807

**Estado:** 100% completado

- Estructura de 4 proyectos desacoplados (`Core.Domain`, `Core.Application`, `Infrastructure.Persistence`, `Presentation.API`)
- `BaseEntity` con `Guid`, `CreatedAt` UTC, `IsDeleted` y `FarmId` (Multi-Tenant)
- `ExceptionMiddleware` que responde en formato **RFC 7807** (`application/problem+json`)
- Excepciones personalizadas: `SanitaryWithholdException` e `InsufficientStockException`
- `DiagnosticsController` con endpoints de prueba (400, 404, 500)
- 19 pruebas unitarias con xUnit + Moq

**Evidencias:**
| Endpoint | Código | Descripción |
|----------|--------|-------------|
| `GET /api/diagnostics/test-400-milk` | 400 | Retiro antibiótico |
| `GET /api/diagnostics/test-400-stock` | 400 | Stock insuficiente |
| `GET /api/diagnostics/test-404` | 404 | Recurso no encontrado |
| `GET /api/diagnostics/test-500` | 500 | Error interno (sin stack trace) |

### ✅ Fase 2: Persistencia, Fluent API y Data Seeding

**Estado:** 100% completado

- `ApplicationDbContext` con filtro global Multi-Tenant (`HasQueryFilter`)
- Configuraciones Fluent API explícitas (`IEntityTypeConfiguration<T>`)
- Precisión `decimal(18,2)` en litros, stock y hectáreas
- `DeleteBehavior.Restrict` en todas las relaciones críticas
- Índices únicos compuestos (`FarmId + EarTag`, `FarmId + Name`)
- `DataSeeder` calibrado con `DateTime.UtcNow` (alertas encendidas al iniciar)
- Migración `InitialCreate` versionada

**Datos sembrados calibrados:**
| Registro | Valor | Alerta Activada |
|----------|-------|-----------------|
| Vaca V-014 "Mariposa" | `IsMilkWithheld = true` | 🔴 Bloqueo de leche al tanque |
| Insumo "Sal mineralizada" | `CurrentStock = 8`, `MinStock = 10` | 🔴 Stock crítico |
| Rutina "Suministro de sal" | `LastCompletedDate` hace 49h | 🔴 Alerta 48h vencida |

### ✅ Fase 3: Seguridad Stateless, JWT y RBAC

**Estado:** 100% completado

- Autenticación con **JWT firmado con HMAC-SHA256**
- Claim inmutable `farm_id` para aislamiento Multi-Tenant
- Prevención de **BOLA/IDOR** (el `FarmId` NUNCA se recibe por URL)
- Autorización RBAC con `[Authorize(Roles = "...")]`
- Validación defensiva con **FluentValidation**
- Hashing de contraseñas con **SHA-256**
- `ClockSkew = TimeSpan.Zero` (sin tolerancia de reloj)

---

## 🗄️ Esquema de Base de Datos (PostgreSQL 15)

### Entidades Principales

| Tabla | Descripción | Campos Clave |
|-------|-------------|--------------|
| **Farms** | Fincas/Unidades de producción | `Id`, `Name`, `MilkingType`, `TankCapacityLiters` |
| **Users** | Usuarios con roles RBAC | `Id`, `FarmId`, `Username`, `Role`, `PasswordHash` |
| **Paddocks** | Potreros | `Id`, `FarmId`, `AreaHectares`, `RestDaysRequired`, `Status` |
| **Batches** | Lotes de ganado | `Id`, `FarmId`, `CurrentPaddockId`, `HeadCount`, `LastSaltDate` |
| **Cows** | Vacas individuales | `Id`, `FarmId`, `BatchId`, `EarTag`, `IsMilkWithheld` |
| **MilkingRecords** | Registros de ordeño | `Id`, `FarmId`, `BatchId`, `CowId`, `Shift`, `Liters` |
| **Supplies** | Insumos (sal, mineral, meds) | `Id`, `FarmId`, `Name`, `CurrentStock`, `MinStock` |
| **SupplyMovements** | Movimientos de inventario | `Id`, `FarmId`, `SupplyId`, `Quantity`, `MovementType` |
| **MaintenanceRoutines** | Tareas recurrentes | `Id`, `FarmId`, `TaskType`, `FrequencyDays`, `Status` |

### Relaciones y Restricciones

```mermaid
erDiagram
    FARMS ||--o{ USERS : "1:N"
    FARMS ||--o{ PADDOCKS : "1:N"
    FARMS ||--o{ BATCHES : "1:N"
    FARMS ||--o{ SUPPLIES : "1:N"
    FARMS ||--o{ MAINTENANCE_ROUTINES : "1:N"
    PADDOCKS ||--o{ BATCHES : "1:N"
    BATCHES ||--o{ COWS : "1:N"
    BATCHES ||--o{ MILKING_RECORDS : "1:N"
    COWS ||--o{ MILKING_RECORDS : "0:N"
    SUPPLIES ||--o{ SUPPLY_MOVEMENTS : "1:N"
    
## 🔐 Convenciones Técnicas

| Elemento | Regla | Propósito |
|----------|-------|-----------|
| **PK** | `uuid` generado en `BaseEntity` | Identificadores no enumerables (mitiga IDOR) |
| **FK** | `ON DELETE RESTRICT` en todas | Integridad histórica de producción y sanidad |
| **Decimales** | `numeric(18,2)` | Precisión exacta en litros, stock y hectáreas |
| **Enums** | Convertidos a `string` con `HasConversion<string>()` | Legibilidad en BD y reportes |
| **Fechas** | `timestamptz` en UTC (`DateTime.UtcNow`) | Coherencia de cálculos 48h / 15d / 30d |
| **Soft Delete** | `IsDeleted` + `DeletedAt` + `HasQueryFilter` | Auditoría sin pérdida física de datos |
| **Multi-Tenant** | `FarmId` en todas las tablas + filtro global | Aislamiento total entre fincas |
| **Unicidad de ordeño** | Índice compuesto (FarmId, BatchId, CowId, Fecha, Shift) | Impide duplicar turno AM/PM |

---

## 👥 Sistema de Roles (RBAC)

| Rol | Usuario | Contraseña | Permisos | Restricciones |
|-----|---------|------------|----------|---------------|
| **AdminFinca** | `admin` | `admin123` | Acceso total: configuración, KPIs, CRUD completo, gestión de usuarios | Ninguna dentro de su finca |
| **OrdenadorCapataz** | `capataz` | `capataz123` | Registro de litros AM/PM, rotación de potreros, confirmación de rutinas | Eliminar lotes/fincas, alterar historiales médicos, gestionar usuarios |
| **Veterinario** | `veterinario` | `vet123` | Consulta clínica, aplicación de fármacos, gestión de retiro sanitario | Alterar configuración de finca, producción comercial |

---

Prevención de BOLA/IDOR

// El FarmId NUNCA se recibe por URL, body o query params
// Se extrae exclusivamente del claim JWT
public class TenantProvider : ITenantProvider
{
    public Guid GetCurrentFarmId()
    {
        var farmIdClaim = _httpContextAccessor.HttpContext?.User
            .FindFirst("farm_id")?.Value;
        return Guid.Parse(farmIdClaim);
    }
}

El TenantProvider inyecta el farm_id en el HasQueryFilter global de EF Core, garantizando aislamiento total entre fincas.
📊 Reglas de Negocio Críticas
1. Retiro Antibiótico (HTTP 400)
{
  "type": "https://sigmo.unet.edu.ve/errors/sanitary-withhold-violation",
  "title": "Violación de Regla de Negocio",
  "status": 400,
  "detail": "La vaca con arete 'V-014' está en periodo de retiro por antibióticos."
}
2. Stock Insuficiente (HTTP 400)

{
  "type": "https://sigmo.unet.edu.ve/errors/insufficient-stock",
  "title": "Violación de Regla de Negocio",
  "status": 400,
  "detail": "Stock insuficiente de 'Sal mineralizada'. Solicitado: 50, disponible: 10."
}

---

## 🔄 Rutinas Recurrentes Automatizadas

| Rutina | Frecuencia | Acción | Alerta |
|--------|-----------|--------|--------|
| **Suministro de sal** | Cada 48h (2 días) | Alerta si `LastSaltDate` ≥ 48 horas | 🔴 Pulsación visual si vencida |
| **Limpieza de vaquera/corrales** | Cada 15 días | Alerta si `LastCompletedDate` ≥ 15 días | 🟠 Marcada como DueToday |
| **Llenado y sanitización de tanques** | Cada 30 días | Alerta si `LastCompletedDate` ≥ 30 días | 🔴 Marcada como Overdue |
| **Rotación de potreros** | Variable | Calcula días de ocupación vs. descanso | 🔴 Si `DiasOcupados > MaxStayDays` |

---
Instalación Rápida
Requisitos

    Docker Desktop
    .NET 10 SDK
    Node.js 20 LTS

Con Docker Compose (Recomendado)
# Clonar repositorio
git clone https://github.com/alejomm05/sigmo-unet.git
cd sigmo-unet

# Levantar todos los servicios
docker compose up --build -d

# Verificar estado
docker compose ps


---

## 🌐 Puntos de Acceso

| Servicio | URL | Descripción |
|----------|-----|-------------|
| **Frontend** | http://localhost:3000 | Interfaz de usuario SPA (React 18) |
| **API REST** | http://localhost:8080/api | Endpoints de la aplicación |
| **Swagger UI** | http://localhost:8080/swagger | Documentación interactiva de la API |
| **Health Check** | http://localhost:8080/health | Verificación de estado del servicio |
| **PostgreSQL** | localhost:55433 | Base de datos (usuario: postgres, pass: postgres) |
| **Diagnostics** | http://localhost:8080/api/diagnostics | Endpoints de prueba RFC 7807 |

---


## 📊 KPIs Implementados

| KPI | Fórmula | Alerta |
|-----|---------|--------|
| **Producción Diaria Total (L)** | `Sum(Litros_AM) + Sum(Litros_PM)` | 🔴 Variación > 10% vs. día anterior |
| **Promedio Litros/Vaca Activa** | `ProducciónTotal / TotalVacasEnOrdeño` | 🔴 Caída > 10% vs. promedio móvil 7 días |
| **Ocupación del Tanque de Frío (%)** | `(LitrosAlmacenados / CapacidadTanque) * 100` | 🟠 > 85% de capacidad |
| **Cumplimiento de Rutinas (%)** | `(TareasCompletadas / TareasProgramadas) * 100` | 🔴 ≥ 1 tarea en estado Overdue |
| **Índice de Rotación de Potreros** | `DíasOcupados = FechaActual - PaddockEntryDate` | 🔴 Si `DíasOcupados > MaxStayDays` |
| **Frecuencia de Suministro de Sal** | `HorasTranscurridas = FechaActual - LastSaltDate` | 🔴 Pulsación si ≥ 48 horas |
| **Cobertura de Stock Crítico (Días)** | `CurrentStock / ConsumoPromedioDiario` | 🔴 Si `CurrentStock ≤ MinStock` |
| **Tasa de Morbilidad / Leche en Retiro** | `(Vacas con IsMilkWithheld=true / TotalVacasEnOrdeño) * 100` | 🔴 Si > 5% del rebaño |


Desarrollo Local (sin Docker)
# Backend
cd src/SIGMO.Presentation.API
dotnet restore
dotnet ef database update
dotnet run

# Frontend (en otra terminal)
cd src/sigmo-web-frontend
npm install
npm run dev

# Ejecutar todas las pruebas
dotnet test SIGMO.sln

# Resultado esperado: 19/19 pruebas pasando

Cobertura:

    MilkingService: registro híbrido, retiro antibiótico, turnos duplicados
    PaddockRotationService: cálculo de días, sugerencia automática
    RoutineSchedulerService: alertas 48h, 15d, 30d
    SupplyInventoryService: descuento de stock, MinStock
    ExceptionMiddleware: RFC 7807, ocultamiento de stack trace

 Estructura del Proyecto

 sigmo-unet/
├── src/
│   ├── SIGMO.Core.Domain/              # Núcleo puro (sin dependencias)
│   │   ├── Entities/                   # Farm, User, Cow, Batch, Paddock...
│   │   ├── Enums/                      # MilkingSystemType, UserRole...
│   │   └── Exceptions/                 # DomainException, SanitaryWithhold...
│   │
│   ├── SIGMO.Core.Application/         # Casos de uso
│   │   ├── DTOs/                       # CreateMilkingDto, LoginDto...
│   │   ├── Interfaces/                 # ITenantProvider, IRepository<T>...
│   │   ├── Services/                   # MilkingService, PaddockRotation...
│   │   └── Validators/                 # FluentValidation
│   │
│   ├── SIGMO.Infrastructure.Persistence/  # Acceso a datos
│   │   ├── Context/                    # ApplicationDbContext
│   │   ├── Configurations/             # IEntityTypeConfiguration<T>
│   │   ├── Repositories/               # Patrón Repository
│   │   ├── Migrations/                 # EF Core Migrations
│   │   └── Seed/                       # DataSeeder calibrado
│   │
│   ├── SIGMO.Presentation.API/         # API REST
│   │   ├── Controllers/                # Auth, Milking, Paddock, Supply...
│   │   ├── Middlewares/                # ExceptionMiddleware (RFC 7807)
│   │   └── Program.cs                  # DI, JWT, CORS, Swagger
│   │
│   ├── SIGMO.Tests.Unit/               # Pruebas xUnit + Moq
│   └── sigmo-web-frontend/             # React 18 + Vite + Tailwind
│
├── docker-compose.yml                  # Orquestación de servicios
├── SIGMO.sln                           # Solución .NET
├── .gitignore
└── README.md

Stack Tecnológico
Backend

    .NET 10 (C# 14) - Framework principal
    ASP.NET Core Web API - API REST
    Entity Framework Core 10 - ORM
    PostgreSQL 15 - Base de datos
    FluentValidation 11.9 - Validación declarativa
    Swashbuckle 7.2 - Swagger/OpenAPI

Seguridad

    JWT con HMAC-SHA256
    SHA-256 para hashing de contraseñas
    RBAC con roles granulares
    Multi-Tenant por FarmId

Frontend

    React 18 + TypeScript
    Vite - Build tool
    Tailwind CSS - Estilos
    Axios - Cliente HTTP

DevOps

    Docker + Docker Compose
    Nginx Alpine - Servidor web


Endpoints Principales
Autenticación
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "admin123"
}

Response 200:
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "role": "AdminFinca",
  "farmId": "11111111-1111-1111-1111-111111111111"
}

Registro de Ordeño (Protegido)
POST /api/milking
Authorization: Bearer <token>
Content-Type: application/json

{
  "batchId": "22222222-2222-2222-2222-222222222222",
  "shift": "AM",
  "liters": 25.5,
  "destination": "Tank"
}
Diagnóstico RFC 7807

GET /api/diagnostics/test-400-milk

Response 400:
{
  "type": "https://sigmo.unet.edu.ve/errors/sanitary-withhold-violation",
  "title": "Violación de Regla de Negocio",
  "status": 400,
  "detail": "La vaca con arete 'V-014' está en periodo de retiro por antibióticos.",
  "instance": "/api/diagnostics/test-400-milk"
}
🎓 Aprendizajes y Reflexiones

    Arquitectura Onion proporciona desacoplamiento total y facilita el testing unitario aislado.
    RFC 7807 es esencial para APIs profesionales, estandarizando el manejo de errores.
    Prevención de BOLA/IDOR mediante claims JWT debe implementarse desde el diseño inicial.
    Data Seeding calibrado con fechas relativas permite demostrar alertas sin esperar tiempo real.
    Multi-Tenant con HasQueryFilter global garantiza aislamiento transparente.

Licencia
Este proyecto está bajo la licencia MIT. Ver LICENSE
 para más detalles.

Autor
Douglas Alejandro Aliendres Moreno
GitHub

Universidad Nacional Experimental del Táchira (UNET)
C.I. V-31.123.065
<div align="center">

Desarrollado como proyecto académico para la cátedra de Desarrollo de Aplicaciones Web
San Cristóbal, Estado Táchira, Venezuela - Diciembre 2026
</div>