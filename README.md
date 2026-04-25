# Parcial Programación

Proyecto ASP.NET Core MVC desplegado en Render.

## URL
https://parcial-pogramacion.onrender.com

## Funcionalidades

- Autenticación con Identity
- Catálogo de cursos con filtros
- Inscripción con validaciones:
  - Cupo máximo
  - Conflicto de horario
- Panel Coordinador:
  - CRUD de cursos
  - Gestión de matrículas
- Uso de sesión (último curso)
- Cache Redis (listado cursos)

## Variables de entorno

- ASPNETCORE_ENVIRONMENT=Production
- ASPNETCORE_URLS=http://0.0.0.0:${PORT}
- ConnectionStrings__DefaultConnection
- Redis__ConnectionString

## Tecnologías

- ASP.NET Core 8
- Entity Framework Core
- SQLite
- Redis
- Render
