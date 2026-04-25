# ❄ AiresManager — Gestor de Mantenimiento de Aires Acondicionados

API REST en **ASP.NET Core 9** con arquitectura **Clean Architecture** idéntica a DenounceBeasts.

---

## 🏗 Arquitectura (5 capas — igual que DenounceBeasts)

```
AiresManager/
├── AiresManager.sln
│
├── AiresManager.Domain/              ← Entidades puras (sin dependencias)
│   └── Entities/
│       ├── BaseEntity.cs             ← Clase abstracta base (Id, CreatedAt, IsActive)
│       ├── Cliente.cs
│       ├── Tecnico.cs
│       ├── Equipo.cs
│       └── Servicio.cs
│
├── AiresManager.Persistence/         ← DbContext + Migraciones + Seeder
│   ├── ApplicationDbContext.cs
│   └── SeederDb.cs
│
├── AiresManager.Infrastructure/      ← Repositorios + UnitOfWork
│   ├── Contracts/
│   │   ├── IRepository.cs            ← Repositorio genérico (como DenounceBeasts)
│   │   ├── IEquipoRepository.cs      ← Especializado (como IMunicipalityRepository)
│   │   ├── IServicioRepository.cs
│   │   └── IUnitOfWork.cs
│   └── Repositories/
│       ├── GenericRepository.cs
│       ├── EquipoRepository.cs
│       ├── ServicioRepository.cs
│       └── UnitOfWork.cs
│
├── AiresManager.Application/         ← DTOs + Contratos + Servicios + Mapping
│   ├── Contracts/
│   │   └── IServices.cs              ← IClienteService, ITecnicoService, etc.
│   ├── DTOs/
│   │   ├── ClienteDto.cs
│   │   ├── TecnicoDto.cs
│   │   └── EquipoServicioDto.cs
│   ├── Services/
│   │   └── Services.cs               ← ClienteService, TecnicoService, etc.
│   └── Mapping/
│       └── MappingProfile.cs         ← AutoMapper
│
└── AiresManager.API/                 ← Web API (Controllers + Program.cs)
    ├── Controllers/
    │   ├── ClientesController.cs
    │   ├── TecnicosController.cs
    │   ├── EquiposController.cs
    │   └── ServiciosController.cs
    ├── Program.cs
    └── appsettings.json
```

---

## 🚀 Cómo ejecutar

### Prerrequisitos
- .NET 9 SDK
- SQL Server (local o Express)
- Visual Studio 2022 o VS Code

### 1. Configurar conexión
En `AiresManager.API/appsettings.json`:
```json
"MainConnection": "Server=.;Database=AiresManagerDb;Trusted_Connection=True;TrustServerCertificate=True"
```
Si usas instancia nombrada: `Server=.\SQLEXPRESS`

### 2. Crear migración inicial
```bash
cd AiresManager.API
dotnet ef migrations add Init --project ../AiresManager.Persistence
dotnet ef database update
```
> La base de datos se crea **automáticamente** al iniciar la API gracias a `db.Database.Migrate()` en `Program.cs`.

### 3. Ejecutar
```bash
dotnet run --project AiresManager.API
```
Abre: `http://localhost:5150/openapi/v1.json`

---

## 📡 Endpoints disponibles

### Clientes
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET    | /api/clientes | Listar todos |
| GET    | /api/clientes/{id} | Obtener por ID |
| POST   | /api/clientes | Crear |
| PUT    | /api/clientes/{id} | Actualizar |
| DELETE | /api/clientes/{id} | Eliminar |

### Técnicos
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET    | /api/tecnicos | Listar todos |
| GET    | /api/tecnicos/{id} | Obtener por ID |
| POST   | /api/tecnicos | Crear |
| PUT    | /api/tecnicos/{id} | Actualizar |
| DELETE | /api/tecnicos/{id} | Eliminar |

### Equipos
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET    | /api/equipos | Listar todos (con cliente) |
| GET    | /api/equipos/{id} | Obtener por ID |
| GET    | /api/equipos/por-cliente/{clienteId} | Filtrar por cliente |
| POST   | /api/equipos | Crear |
| PUT    | /api/equipos/{id} | Actualizar |
| DELETE | /api/equipos/{id} | Eliminar |

### Servicios
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET    | /api/servicios | Listar todos (con detalles) |
| GET    | /api/servicios/{id} | Obtener por ID |
| GET    | /api/servicios/por-estado/{estado} | Filtrar: Pendiente/En Proceso/Completado/Cancelado |
| GET    | /api/servicios/por-equipo/{equipoId} | Por equipo |
| POST   | /api/servicios | Crear |
| PUT    | /api/servicios/{id} | Actualizar |
| DELETE | /api/servicios/{id} | Eliminar |

---

## 🧩 Patrones implementados (igual que DenounceBeasts)

| Patrón | Implementación |
|--------|---------------|
| Repository Pattern | `GenericRepository<T>` + repositorios especializados |
| Unit of Work | `UnitOfWork` + `IUnitOfWork` |
| Service Layer | `IClienteService`, `ITecnicoService`, etc. |
| DTO Pattern | Create/Update/Read DTOs separados |
| AutoMapper | `MappingProfile` con mapeos de entidades a DTOs |
| Clean Architecture | Domain → Persistence → Infrastructure → Application → API |
| Seeding | `SeederDb.SeedData()` con datos de ejemplo |
