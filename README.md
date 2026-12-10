# GameGear

Tienda web de hardware gamer desarrollada con ASP.NET Core MVC (.NET 8) y SQL Server.

## Estructura

- `GameGear.Core` – Lógica de negocio, modelos, reglas y acceso a datos.
- `GameGear.Web` – Aplicación web (controladores, vistas, estáticos).
- `GameGear.ConsoleTest` – Proyecto de consola para pruebas.
- `Database/GameGear.sql` – Script de la base de datos (SQL Server).

## Requisitos

- .NET 8 SDK
- SQL Server / SQL Server Express
- Visual Studio 2022 (o `dotnet` CLI)

## Cómo ejecutarlo

1. Ejecutar `Database/GameGear.sql` en SSMS (crea la base de datos `GameGear`, tablas y datos de prueba).
2. Revisar la cadena de conexión en `GameGear.Web/appsettings.json` y ajustarla a tu servidor.
3. Ejecutar:

```bash
dotnet run --project GameGear.Web
```

## Roles

- **Administrador**: gestiona productos.
- **Cliente**: compra, califica productos y gestiona su perfil.

Actualización para ejecutar las pruebas automatizadas de GameGear.
