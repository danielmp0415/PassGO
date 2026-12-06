# PassGO — Sistema de gestión de pasaportes

Sistema distribuido para gestionar solicitudes, pagos y entregas de pasaportes, construido en C# / .NET con una arquitectura en capas. Proyecto académico desarrollado en equipo de 4 personas.

## Arquitectura

| Proyecto | Tipo | Descripción |
|---|---|---|
| **Core** | ASP.NET Core Web API (.NET 10) | Núcleo del dominio: usuarios, empleados, solicitudes, pasaportes y datos de tutores. Expone Swagger. |
| **CoreApplication** | ASP.NET Core MVC (.NET 10) | Aplicación interna de administración con autenticación por cookies y reportes. |
| **Integracion** | ASP.NET Core Web API (.NET 10) | Capa intermedia que consumen los canales (Web y Caja) y que delega en Core. |
| **Caja** | Windows Forms (.NET 10) | Aplicación de ventanilla: registro de solicitudes (adultos y menores), cobro, facturas en PDF (iText), entregas y reportes. |
| **ApiDispatcherr** | Consola + NServiceBus (.NET 10) | Procesa en segundo plano los comandos enviados desde Caja y llama a la API con reintentos inmediatos y diferidos. |
| **Web** | ASP.NET Web Forms (.NET Framework 4.8) | Portal del ciudadano: registro, inicio de sesión, solicitud, renovación y consulta de pasaportes. |

## Tecnologías

- C#, .NET 10, .NET Framework 4.8
- ASP.NET Core (Web API y MVC), ASP.NET Web Forms, Windows Forms
- Entity Framework Core 10 + SQL Server (LocalDB)
- NServiceBus (mensajería con reintentos)
- Swagger / OpenAPI, log4net, iText (PDF), Bootstrap

## Requisitos

- Windows
- Visual Studio 2022 o posterior, con las cargas de trabajo **ASP.NET y desarrollo web** y **Desarrollo de escritorio de .NET**
- SDK de .NET 10
- SQL Server LocalDB (se instala con Visual Studio)
- [`sqlcmd`](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility), para cargar los datos de prueba

## Puesta en marcha

1. Clonar el repositorio y abrir `PassGO.sln` en Visual Studio. Los paquetes NuGet se restauran al compilar.
2. Crear las bases de datos y cargar los datos de prueba con un solo comando, desde la raíz del repositorio:

   ```powershell
   powershell -ExecutionPolicy Bypass -File database\setup.ps1
   ```

   El script crea las cuatro bases de datos y carga los datos de prueba. Se puede volver a ejecutar para restablecer los datos.

   | Base | Usada por | Se crea con |
   |---|---|---|
   | `CoreDB` | Core, CoreApplication | Migraciones de EF Core |
   | `IntegracionDB` | Integracion | Migraciones de EF Core |
   | `CajaDB` | Caja (copia local) | [`schema.sql`](database/schema.sql) + [`caja-procedimientos.sql`](database/caja-procedimientos.sql) |
   | `WebDB` | Web (copia local) | [`web-schema.sql`](database/web-schema.sql) |

   - Los datos de prueba están en [`database/seed.sql`](database/seed.sql).
   - Para usar otra instancia de SQL Server: `-Server "localhost\SQLEXPRESS"` (también hay que ajustar las cadenas de conexión de los `appsettings.json`, `Caja/app.config` y `Web/Web.config`).
   - Para crear las bases vacías: `-SkipSeed`.
3. Configurar varios proyectos de inicio (clic derecho en la solución → *Configurar proyectos de inicio*): **Core**, **Integracion**, **ApiDispatcherr**, y el canal que se quiera probar (**Caja** o **Web**).

### Credenciales de prueba

Todos los datos de prueba son ficticios.

| Aplicación | Usuario | Clave |
|---|---|---|
| CoreApplication (solo rol `admin`) y Caja | `admin` | `Admin123!` |
| Caja | `cajero` | `Cajero123!` |
| Web (se inicia sesión con la cédula) | `100000001` | `Prueba123!` |
| Web | `100000002` | `Prueba123!` |

Los datos incluyen solicitudes en distintos estados (pendiente, aprobada, enviada), una solicitud de menor con su tutora y pasaportes entregados y por imprimir.

### Puertos por defecto

| Servicio | URL |
|---|---|
| Core | `https://localhost:44341` (IIS Express) / `https://localhost:7061` |
| Integracion | `https://localhost:7004` |
| CoreApplication | `https://localhost:7222` |
| Web | `https://localhost:44322` |

La dirección de Core que usa Integracion se configura en `Integracion/appsettings.json` (`CoreApiUrl`). Las cadenas de conexión están en los `appsettings.json` de cada API.
