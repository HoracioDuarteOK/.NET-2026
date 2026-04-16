# Ejercicio 2 - Entity Framework Core y LINQ

Aplicacion ASP.NET Core MVC para gestion de paises, confederaciones y deportes.

Este proyecto sustituye la capa en memoria por acceso real a SQL Server usando:

- Entity Framework Core (enfoque Model First)
- Migraciones de EF Core
- LINQ para consultas y operaciones CRUD


## Configuracion de base de datos

La conexion esta en:

- `Ejercicio1puntonet/appsettings.json`
- `Ejercicio1puntonet/appsettings.Development.json`

## Como ejecutar

Desde la carpeta `Ejercicio1puntonet`:

1. Restaurar paquetes:
   - `dotnet restore`
2. Aplicar migraciones:
   - `dotnet ef database update`
3. Ejecutar:
   - `dotnet run`

La aplicacion queda disponible en la URL mostrada por consola (por defecto `http://localhost:5078`).

Horacio Duarte
Levantar en https://localhost:7084/pais
Este es el primer ejercicio práctico 2026 de .NET.

Proyecto: Ejercicio1puntonet

Descripción: Aplicación prototipo para administrar Paises, Confederaciones y Deportes. Implementa CRUD básico, búsqueda y paginación en memoria."# .NET-2026" 
# .NET-2026
