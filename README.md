#  SIGMO-UNET

### Sistema Integral de Gestión y Mantenimiento del Ordeño

> Plataforma web empresarial para la automatización de la gestión operativa, sanitaria y de mantenimiento del ordeño en fincas ganaderas.

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet)
![C# 14](https://img.shields.io/badge/C%23-14-239120?style=flat-square&logo=csharp)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?style=flat-square&logo=postgresql)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=flat-square&logo=docker)
![React](https://img.shields.io/badge/React-18-61DAFB?style=flat-square&logo=react)
![JWT](https://img.shields.io/badge/JWT-HS256-000000?style=flat-square)
![xUnit](https://img.shields.io/badge/Tests-19%2F19%20Passed-0078D4?style=flat-square)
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

## Arquitectura Onion (4 Capas)

```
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
│   EF Core 10 · PostgreSQL 16 · Repositories     │
└─────────────────────────────────────────────────┘
```

---

## Fases Implementadas

### Fase 1: Arquitectura Onion y Resiliencia RFC 7807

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

### Fase 2: Persistencia, Fluent API y Data Seeding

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
| Vaca V-002 "Estrella" | `IsMilkWithheld = true` | 🔴 Bloqueo de leche al tanque |
| Insumo "Sal mineralizada" | `CurrentStock = 35`, `MinStock = 50` | 🔴 Stock crítico |
| Rutina "Suministro de sal" | `LastCompletedDate` hace 49h | 🔴 Alerta 48h vencida |

### Fase 3: Seguridad Corporativa (JWT, RBAC y RFC 7807)

**Estado:** 100% completado

- Autenticación stateless con **JWT firmado con HMAC-SHA256** (clave ≥ 32 caracteres, `ClockSkew = TimeSpan.Zero`)
- Claims emitidos: `sub` (userId), `email`, `role`, `farm_id`, `jti`
- **Prevención BOLA/IDOR**: `HttpTenantProvider` extrae `farm_id` exclusivamente del claim JWT (elimina dependencia del header `X-Farm-Id` editable)
- Pipeline de seguridad en `Program.cs`: `UseAuthentication()` antes de `UseAuthorization()`
- Autorización RBAC con `[Authorize]` a nivel de controlador y `[Authorize(Roles = "Admin")]` en operaciones críticas
- **ExceptionMiddleware** con respuestas RFC 7807 (`application/problem+json`) para 400, 401, 403, 404 y 500
- Hashing de contraseñas con **PBKDF2** (nunca en texto plano)
- Login cross-tenant con `.IgnoreQueryFilters()` (el filtro global de EF exige `FarmId` pero el login debe funcionar sin JWT)
- **Colección Postman** con 9 tests y captura automática de tokens (`docs/SIGMO-UNET_Fase3.postman_collection.json`)

**Matriz RBAC verificada en ejecución:**

| Escenario | Rol | Endpoint | Resultado |
|-----------|-----|----------|-----------|
| Login Admin | `admin@sigmo.unet.edu.ve` | `POST /api/auth/login` | ✅ 200 + JWT |
| Login Milker | `capataz@sigmo.unet.edu.ve` | `POST /api/auth/login` | ✅ 200 + JWT |
| Login Veterinarian | `vet@sigmo.unet.edu.ve` | `POST /api/auth/login` | ✅ 200 + JWT |
| Sin token | — | `GET /api/cows` | 🔴 401 RFC 7807 |
| Con token Admin | Admin | `GET /api/cows` | ✅ 200 |
| Con token Veterinarian | Veterinarian | `POST /api/supplies/{id}/consume` | 🔴 403 Forbidden |
| Con token Admin | Admin | `POST /api/supplies/{id}/consume` | ✅ 200 |
| Datos inválidos | Admin | `POST /api/milking` (liters: -5) | 🔴 400 RFC 7807 |
| Recurso inexistente | Admin | `GET /api/cows/9999...` | 🔴 404 RFC 7807 |

**Ejemplo de respuesta RFC 7807 (404):**

```json
{
  "type": "https://sigmo.unet.edu.ve/errors/not-found",
  "title": "Recurso no encontrado",
  "status": 404,
  "detail": "No se encontró la vaca con id '99999999-9999-9999-9999-999999999999'.",
  "instance": "/api/cows/99999999-9999-9999-9999-999999999999",
  "traceId": "0HNQN9KF0NRII:00000001"
}
```

### Fase 4: Cliente SPA React, Branding y Pruebas Unitarias

**Estado:** 100% completado

#### Arquitectura Modular del Frontend

- **AuthContext**: Gestión de estado de autenticación (login/logout/token en `localStorage`, rutas protegidas)
- **ThemeContext**: Modo claro/oscuro persistido con cambio dinámico de logotipo
- **services/api.ts**: Cliente Axios con interceptor JWT (inyecta `Bearer <token>`) y manejo de errores 401/403
- **ProtectedRoute**: Componente que redirige a `/login` si no hay token

#### Branding Oficial SIGMO-UNET

Aplicación de la regla 60-30-10 según la Propuesta Técnica:

| Token | Nombre | HEX | Uso |
|-------|--------|-----|-----|
| `brand.primary` | Saddle Brown (Marrón Cuero) | `#5C3A21` | Botones principales, header, títulos |
| `brand.dark` | Espresso Brown (Marrón Café) | `#3E2723` | Hover, fondo modo oscuro |
| `brand.accent` | Caramel Tan (Marrón Caramelo) | `#A47148` | Acentos, gráficos, logo modo oscuro |
| `brand.milk` | Pure Milk White | `#FFFFFF` | Tarjetas, fondos claros |
| `brand.cream` | Warm Cream | `#FAF7F2` | Canvas general, filas alternas |
| `brand.sand` | Sandstone | `#E6DDD3` | Bordes, inputs, divisores |

**Tipografía:** Plus Jakarta Sans (títulos/KPIs) + Inter (cuerpo/tablas) vía Google Fonts.

#### Dashboard KPI Reactivo (Cero F5)

- Actualización instantánea de KPIs tras crear/editar en modales
- KPIs: Total Vacas, En Retiro Sanitario, Stock Crítico, Litros Hoy
- Tabla de vacas con columna "Acciones" visible solo para rol Admin (RBAC en UI)
- Badges semánticos: verde (activo), naranja (retiro sanitario), rojo (stock crítico)

#### Modo Claro/Oscuro

- Toggle dinámico en header (🌙/☀️) presente en todas las rutas
- Logo dinámico: `unet-logo.png` (modo claro) / `unet-logo-dark.png` (modo oscuro)
- Persistencia en `localStorage`
- Paleta completa adaptada: fondos, tarjetas, tablas, inputs, badges

#### Pruebas Unitarias Aisladas

- Framework: **xUnit + FluentAssertions + Moq**
- Resultado: **19/19 Passed**
- Patrón: **AAA** (Arrange-Act-Assert) con `Mock<IRepository>`
- Ejecución: `dotnet test` pasa 100% verde con Docker y PostgreSQL apagados
- Casos cubiertos: retiro antibiótico, alerta de sal >48h, interceptor SoftDelete, `KeyNotFoundException`, stock insuficiente

```bash
# Verificar pruebas sin BD
docker compose down
dotnet test tests/Tests.Unit/Tests.Unit.csproj

# Resultado esperado:
# Passed!  - Failed: 0, Passed: 19, Skipped: 0, Total: 19
```

---

## Historial de Commits Atómicos (Trazabilidad Incremental)

Resuelve la observación del profesor sobre el commit monolítico (`9c1a5b4`). Cada cambio tiene su propio commit descriptivo:

| Hash | Mensaje | Fase |
|------|---------|------|
| `c32ccf2` | feat(web): apply official SIGMO-UNET branding palette and full dark mode | F4 |
| `e3464fa` | feat(phase4): integrate React SPA with JWT authentication, RBAC, and KPI dashboard | F4 |
| `795a37d` | docs(postman): add Phase 3 collection with 9 tests and automatic token capture | F3 |
| `34898c6` | feat(rbac): protect controllers with [Authorize] and enforce role-based access | F3 |
| `8f5b1ef` | feat(seed): add Milker and Veterinarian users for RBAC demonstration | F3 |
| `4cb92de` | fix(rfc7807): serialize instance as string instead of PathString object | F3 |
| `e98407a` | feat(phase3): complete JWT authentication, RBAC, and security pipeline | F3 |
| `d7c15c3` | feat(phase3): complete JWT authentication, RBAC, and Phase 2 Fluent API migrations | F3 |
| `9ffe2b8` | fix(auth): fix login with IgnoreQueryFilters and add UnauthorizedAccessException handler | F3 |
| `651c51d` | chore(di): register IJwtTokenService in AddPersistence | F3 |
| `1f10281` | feat(auth): add POST /api/auth/login endpoint with JWT token generation | F3 |
| `b4a3aa6` | feat(auth): add IJwtTokenService interface and JwtTokenService implementation | F3 |
| `e271714` | fix(persistence): replace physical Remove with explicit SoftDelete in Repository | F2 |
| `d92d230` | docs: Actualizar README con Fases 1, 2 y 3 completas | Docs |

---

## Fallos Detectados y Soluciones Aplicadas

| # | Fallo | Causa Raíz | Solución | Commit |
|---|-------|-----------|----------|--------|
| 1 | POST /api/auth/login devolvía 404 | Imagen Docker obsoleta (AuthController creado después del build) | `docker compose up -d --build api` (rebuild forzado) | — |
| 2 | JwtTokenService no compilaba | Proyecto Infrastructure usa SDK plano, no tiene using implícito de `Microsoft.Extensions.Configuration` | Agregado `using Microsoft.Extensions.Configuration;` | `e98407a` |
| 3 | `WriteAsJsonAsync` con `contentType` fallaba | La sobrecarga requiere `options` antes que `contentType` | Cambiado a `WriteAsJsonAsync(obj, options: null, contentType: "...")` | `4cb92de` |
| 4 | Campo `instance` se serializaba como `{"value":"/api/cows","hasValue":true}` | `context.Request.Path` es `PathString`, no string | Cambiado a `context.Request.Path.Value` | `4cb92de` |
| 5 | Login devolvía 500 tras cambiar `HttpTenantProvider` a claim-only | Filtro global de EF pedía `FarmId` antes de emitir JWT | `AuthController.Login` usa `.IgnoreQueryFilters()` | `9ffe2b8` |
| 6 | `Forbid("Usuario inactivo")` lanzaba excepción | `Forbid(string)` interpreta el texto como scheme de autenticación | Reemplazado por `StatusCode(403, new { message = "..." })` | `1f10281` |
| 7 | `user.Role` no compilaba en `GenerateToken` | `GenerateToken` espera string, `Role` es enum `UserRole` | `user.Role.ToString()` | `1f10281` |
| 8 | Cliente Axios duplicado en frontend | `services/api.ts` (nuevo) y `api/client.ts` (existente) convivían | Migrado interceptor JWT al cliente existente `api/client.ts` | `e3464fa` |
| 9 | Loop de redirección en login fallido | Interceptor redirigía a `/login` ante 401, incluyendo el propio login | Interceptor ignora rutas `/api/auth/login` y `/login` | `e3464fa` |
| 10 | Modo oscuro no funcionaba | `tailwind.config.js` no tenía `darkMode: 'class'` | Agregado `darkMode: 'class'` | `e3464fa` |

---

## Puntos de Acceso y Credenciales

| Servicio | URL | Puerto |
|----------|-----|--------|
| Frontend React | http://localhost:3000 | 3000 |
| API REST + Swagger | http://localhost:8080 | 8080 |
| Swagger UI | http://localhost:8080/swagger | 8080 |
| Health Check (público) | http://localhost:8080/health | 8080 |
| PostgreSQL | localhost:55433 | 55433 |

**Credenciales de prueba:** Ver sección "Sistema de Roles (RBAC)" arriba.

---

## Esquema de Base de Datos (PostgreSQL 16)

### Entidades Principales

| Tabla | Descripción | Campos Clave |
|-------|-------------|--------------|
| **Farms** | Fincas/Unidades de producción | `Id`, `Name`, `MilkingType`, `TankCapacityLiters` |
| **Users** | Usuarios con roles RBAC | `Id`, `FarmId`, `Email`, `Role`, `PasswordHash` |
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
```

---

## Convenciones Técnicas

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

## Sistema de Roles (RBAC)

| Rol (Enum) | Email | Contraseña | GUID | Permisos |
|------------|-------|------------|------|----------|
| **Admin** | `admin@sigmo.unet.edu.ve` | `Sigmo123!` | `22222222-2222-2222-2222-222222222222` | Acceso total: configuración, KPIs, CRUD completo, gestión de insumos |
| **Milker** (Ordeñador) | `capataz@sigmo.unet.edu.ve` | `Capataz123!` | `33333333-3333-3333-3333-333333333334` | Registro de ordeño, consulta de vacas y lotes |
| **Veterinarian** | `vet@sigmo.unet.edu.ve` | `Vet123!` | `33333333-3333-3333-3333-333333333335` | Consulta clínica, retiro sanitario, NO puede consumir insumos |

---

## Prevención de BOLA/IDOR

```csharp
// El FarmId NUNCA se recibe por URL, body o query params
// Se extrae exclusivamente del claim 'farm_id' del JWT
public sealed class HttpTenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public Guid FarmId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User
                .FindFirst("farm_id")?.Value;
            
            if (!Guid.TryParse(claim, out var farmId) || farmId == Guid.Empty)
            {
                throw new UnauthorizedAccessException(
                    "Token JWT inválido o sin claim 'farm_id'.");
            }

            return farmId;
        }
    }
}
```

El `HttpTenantProvider` inyecta el `farm_id` en el `HasQueryFilter` global de EF Core, garantizando aislamiento total entre fincas.

---

## Reglas de Negocio Críticas

### 1. Retiro Antibiótico (HTTP 400)

```json
{
  "type": "https://sigmo.unet.edu.ve/errors/sanitary-withhold-violation",
  "title": "Violación de Regla de Negocio",
  "status": 400,
  "detail": "La vaca con arete 'V-014' está en periodo de retiro por antibióticos."
}
```

### 2. Stock Insuficiente (HTTP 400)

```json
{
  "type": "https://sigmo.unet.edu.ve/errors/insufficient-stock",
  "title": "Violación de Regla de Negocio",
  "status": 400,
  "detail": "Stock insuficiente de 'Sal mineralizada'. Solicitado: 50, disponible: 10."
}
```

---

## Rutinas Recurrentes Automatizadas

| Rutina | Frecuencia | Acción | Alerta |
|--------|-----------|--------|--------|
| **Suministro de sal** | Cada 48h (2 días) | Alerta si `LastSaltDate` ≥ 48 horas | 🔴 Pulsación visual si vencida |
| **Limpieza de vaquera/corrales** | Cada 15 días | Alerta si `LastCompletedDate` ≥ 15 días | 🟠 Marcada como DueToday |
| **Llenado y sanitización de tanques** | Cada 30 días | Alerta si `LastCompletedDate` ≥ 30 días | 🔴 Marcada como Overdue |
| **Rotación de potreros** | Variable | Calcula días de ocupación vs. descanso | 🔴 Si `DiasOcupados > MaxStayDays` |

---

## Instalación Rápida

### Requisitos

- Docker Desktop
- .NET 10 SDK
- Node.js 20 LTS

### Con Docker Compose (Recomendado)

```bash
# Clonar repositorio
git clone https://github.com/alejomm05/sigmo-unet.git
cd sigmo-unet

# Levantar todos los servicios
docker compose up --build -d

# Verificar estado
docker compose ps
```

---

## Puntos de Acceso

| Servicio | URL | Descripción |
|----------|-----|-------------|
| **Frontend** | http://localhost:3000 | Interfaz de usuario SPA (React 18) |
| **API REST** | http://localhost:8080/api | Endpoints de la aplicación |
| **Swagger UI** | http://localhost:8080/swagger | Documentación interactiva de la API |
| **Health Check** | http://localhost:8080/health | Verificación de estado del servicio |
| **PostgreSQL** | localhost:55433 | Base de datos (usuario: sigmo) |
| **Diagnostics** | http://localhost:8080/api/diagnostics | Endpoints de prueba RFC 7807 |

---

## KPIs Implementados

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

---

## Desarrollo Local (sin Docker)

```bash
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
```

**Cobertura:**

- MilkingService: registro híbrido, retiro antibiótico, turnos duplicados
- PaddockRotationService: cálculo de días, sugerencia automática
- RoutineSchedulerService: alertas 48h, 15d, 30d
- SupplyInventoryService: descuento de stock, MinStock
- ExceptionMiddleware: RFC 7807, ocultamiento de stack trace

---

## Estructura del Proyecto

```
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
```

---

## Stack Tecnológico

### Backend

- .NET 10 (C# 14) - Framework principal
- ASP.NET Core Web API - API REST
- Entity Framework Core 10 - ORM
- PostgreSQL 16 - Base de datos
- FluentValidation 11.9 - Validación declarativa
- Swashbuckle 7.2 - Swagger/OpenAPI
- Microsoft.AspNetCore.Authentication.JwtBearer 10.0.0
- System.IdentityModel.Tokens.Jwt 8.3.0

### Seguridad

- JWT con HMAC-SHA256
- PBKDF2 para hashing de contraseñas
- RBAC con roles granulares
- Multi-Tenant por FarmId

### Frontend

- React 18 + TypeScript
- Vite - Build tool
- Tailwind CSS - Estilos
- React Router DOM 6.26
- Axios 1.7 - Cliente HTTP

### DevOps

- Docker + Docker Compose
- Nginx Alpine - Servidor web

---

## Endpoints Principales

### Autenticación

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin@sigmo.unet.edu.ve",
  "password": "Sigmo123!"
}
```

**Response 200:**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "id": "22222222-2222-2222-2222-222222222222",
    "email": "admin@sigmo.unet.edu.ve",
    "role": "Admin",
    "farmId": "11111111-1111-1111-1111-111111111111"
  }
}
```

### Registro de Ordeño (Protegido)

```http
POST /api/milking
Authorization: Bearer <token>
Content-Type: application/json

{
  "batchId": "22222222-2222-2222-2222-222222222222",
  "shift": "AM",
  "liters": 25.5,
  "destination": "Tank"
}
```

### Diagnóstico RFC 7807

```http
GET /api/diagnostics/test-400-milk
```

**Response 400:**

```json
{
  "type": "https://sigmo.unet.edu.ve/errors/sanitary-withhold-violation",
  "title": "Violación de Regla de Negocio",
  "status": 400,
  "detail": "La vaca con arete 'V-014' está en periodo de retiro por antibióticos.",
  "instance": "/api/diagnostics/test-400-milk"
}
```

### Health Check (público, sin token)

```http
GET /health
```

**Response 200:**

```
"Healthy"
```

### Recurso inexistente (RFC 7807)

```http
GET /api/cows/99999999-9999-9999-9999-999999999999
Authorization: Bearer <token>
```

**Response 404:**

```json
{
  "type": "https://sigmo.unet.edu.ve/errors/not-found",
  "title": "Recurso no encontrado",
  "status": 404,
  "detail": "No se encontró la vaca con id '99999999-9999-9999-9999-999999999999'.",
  "instance": "/api/cows/99999999-9999-9999-9999-999999999999"
}
```

---

## Aprendizajes y Reflexiones

- Arquitectura Onion proporciona desacoplamiento total y facilita el testing unitario aislado.
- RFC 7807 es esencial para APIs profesionales, estandarizando el manejo de errores.
- Prevención de BOLA/IDOR mediante claims JWT debe implementarse desde el diseño inicial.
- Data Seeding calibrado con fechas relativas permite demostrar alertas sin esperar tiempo real.
- Multi-Tenant con HasQueryFilter global garantiza aislamiento transparente.
- La prevención de BOLA/IDOR debe implementarse desde el diseño (claims JWT, no headers editables)
- Los commits atómicos resuelven observaciones de auditores y facilitan el code review
- El branding oficial (paleta marrón/caramelo) mejora la identidad visual y la coherencia con la propuesta técnica
- Las pruebas unitarias aisladas (sin BD) certifican la lógica de negocio independientemente de la infraestructura

---

## Licencia

Este proyecto está bajo la licencia MIT. Ver [LICENSE](LICENSE) para más detalles.

## Autor

**Douglas Alejandro Aliendres Moreno**

- GitHub: [@alejomm05](https://github.com/alejomm05)
- Universidad Nacional Experimental del Táchira (UNET)
- C.I. V-31.123.065

<div align="center">

Desarrollado como proyecto académico para la cátedra de Desarrollo de Aplicaciones Web

San Cristóbal, Estado Táchira, Venezuela - Diciembre 2026

</div>
