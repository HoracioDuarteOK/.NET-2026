# Ejercicio 2 - Entity Framework Core y LINQ

Aplicacion ASP.NET Core MVC para gestion de paises, confederaciones y deportes.

## Objetivo cumplido

Este proyecto sustituye la capa en memoria por acceso real a SQL Server usando:

- Entity Framework Core (enfoque Model First)
- Migraciones de EF Core
- LINQ para consultas y operaciones CRUD

## Requisitos

- .NET SDK 10
- SQL Server LocalDB (o una instancia SQL Server accesible)

## Configuracion de base de datos

La conexion esta en:

- `Ejercicio1puntonet/appsettings.json`
- `Ejercicio1puntonet/appsettings.Development.json`

Cadena actual:

`Server=(localdb)\MSSQLLocalDB;Database=Ejercicio1PuntoNetDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`

Si usas otra instancia, cambia `DefaultConnection`.

## Como ejecutar

Desde la carpeta `Ejercicio1puntonet`:

1. Restaurar paquetes:
   - `dotnet restore`
2. Aplicar migraciones:
   - `dotnet ef database update`
3. Ejecutar:
   - `dotnet run`

La aplicacion queda disponible en la URL mostrada por consola (por defecto `http://localhost:5078`).

## Migraciones

Para crear una nueva migracion:

- `dotnet ef migrations add NombreMigracion`

Para aplicar cambios a la base:

- `dotnet ef database update`

## Estructura principal

- `Ejercicio1puntonet/Data/AppDbContext.cs`: contexto EF Core y relaciones.
- `Ejercicio1puntonet/Migrations/`: historial de migraciones.
- `Ejercicio1puntonet/PaisNegocio.cs`: reglas de negocio + consultas LINQ sobre EF.
- `Ejercicio1puntonet/Controllers/PaisController.cs`: controlador MVC.

## Nota

La clase en memoria `BaseDeDatos` fue removida para cumplir el requisito de persistencia real en SQL Server.
# Ejercicio 1 - .NET 2026

Horacio Duarte
Levantar en https://localhost:7084/pais
Este es el primer ejercicio práctico 2026 de .NET.

Proyecto: Ejercicio1puntonet

Descripción: Aplicación prototipo para administrar Paises, Confederaciones y Deportes. Implementa CRUD básico, búsqueda y paginación en memoria."# .NET-2026" 
# .NET-2026
