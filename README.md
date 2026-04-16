# Ejercicios .NET 2026

Este repositorio contiene el prototipo evolucionado durante los ejercicios 1, 2 y 3.
Actualmente incluye una aplicacion MVC con persistencia en SQL Server y una capa de
servicios REST con ASP.NET Core Web API.

Aplicacion ASP.NET Core MVC para gestion de paises, confederaciones y deportes.

## Tecnologias usadas

- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server (LocalDB)
- LINQ
- Swagger (OpenAPI)

## Requisitos

- .NET SDK 10
- SQL Server LocalDB (o una instancia SQL Server accesible)

## Configuracion de base de datos

La cadena de conexion `DefaultConnection` se encuentra en:

- `Ejercicio1puntonet/appsettings.json`
- `Ejercicio1puntonet/appsettings.Development.json`

Valor actual:

`Server=(localdb)\MSSQLLocalDB;Database=Ejercicio1PuntoNetDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`

Si usas otra instancia de SQL Server, actualiza ese valor.

## Como ejecutar

Desde la carpeta `Ejercicio1puntonet`:

1. `dotnet restore`
2. `dotnet ef database update`
3. `dotnet run`

La aplicacion queda disponible en la URL indicada por consola (por defecto `http://localhost:5078`).

## Capa Web API (Ejercicio 3)

Se agrego una API REST para la entidad `Pais` en la ruta base:

- `GET /api/paises`
- `GET /api/paises/{id}`
- `POST /api/paises`
- `PUT /api/paises/{id}`
- `DELETE /api/paises/{id}`

Busqueda por nombre:

- `GET /api/paises?search=arg`

Documentacion Swagger:

- `GET /swagger`
- `GET /swagger/v1/swagger.json`

Codigos HTTP implementados:

- `200 OK` para consultas y actualizaciones exitosas.
- `201 Created` para altas exitosas.
- `204 NoContent` para eliminaciones exitosas.
- `400 BadRequest` para datos invalidos.
- `404 NotFound` cuando el recurso no existe.
- `409 Conflict` para conflictos de negocio (duplicados o regla de eliminacion).

## Migraciones

- Crear una migracion: `dotnet ef migrations add NombreMigracion`
- Aplicar migraciones: `dotnet ef database update`

## Estructura principal

- `Ejercicio1puntonet/Data/AppDbContext.cs`: contexto de EF Core y relaciones.
- `Ejercicio1puntonet/Migrations/`: historial de migraciones.
- `Ejercicio1puntonet/PaisNegocio.cs`: reglas de negocio y consultas con LINQ.
- `Ejercicio1puntonet/Controllers/PaisController.cs`: acciones MVC para el CRUD.
- `Ejercicio1puntonet/Controllers/PaisesApiController.cs`: endpoints REST del ejercicio 3.
- `Ejercicio1puntonet/Models/PaisUpsertRequest.cs`: contrato de entrada para POST/PUT.
