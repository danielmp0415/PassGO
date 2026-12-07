# PassGO

**[English](#english) · [Español](#español)**

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)
![NServiceBus](https://img.shields.io/badge/NServiceBus-messaging-0072C6)

![PassGO admin dashboard](docs/images/admin-dashboard.png)

```mermaid
flowchart LR
    Web["Web<br/>(citizen portal)"] --> Integracion
    Caja["Caja<br/>(desktop)"] -- NServiceBus --> ApiDispatcherr --> Integracion
    Integracion --> Core["Core API"]
    Core --> CoreDB[(CoreDB)]
    CoreApplication["CoreApplication<br/>(admin)"] --> CoreDB
```

| | |
|---|---|
| ![Citizen portal](docs/images/web-home.png) | ![My requests](docs/images/web-my-requests.png) |
| **Web** — citizen portal · *portal del ciudadano* | **Web** — my requests · *mis solicitudes* |
| ![Requests](docs/images/admin-requests.png) | ![Report](docs/images/admin-report.png) |
| **CoreApplication** — requests · *solicitudes* | **CoreApplication** — reports · *reportes* |
| <img src="docs/images/caja-login.png" alt="Caja login" height="300"> | ![Caja request form](docs/images/caja-request-form.png) |
| **Caja** — login | **Caja** — new request · *nueva solicitud* |

---

## English

Distributed system to manage passport applications, payments and deliveries, built with C# / .NET in a layered architecture. Academic project developed by a team of 4.

### Projects

| Project | Type | Role |
|---|---|---|
| **Core** | ASP.NET Core Web API | Domain core: users, employees, requests, passports, guardians. Swagger. |
| **CoreApplication** | ASP.NET Core MVC | Internal admin app: cookie auth, dashboard and reports. |
| **Integracion** | ASP.NET Core Web API | Middle layer used by the channels (Web, Caja); delegates to Core. |
| **Caja** | Windows Forms | Front-desk app: adult/minor requests, payment, PDF invoices (iText), delivery, reports. |
| **ApiDispatcherr** | Console + NServiceBus | Processes Caja commands in the background, with immediate and delayed retries. |
| **Web** | ASP.NET Web Forms (.NET Fx 4.8) | Citizen portal: sign up, log in, apply, renew and check passports. |

**Stack:** .NET 10 · .NET Framework 4.8 · EF Core 10 · SQL Server LocalDB · NServiceBus · Swagger · log4net · iText · Bootstrap

### Getting started

Requires Windows, Visual Studio 2022+ (*ASP.NET and web development* + *.NET desktop development*), .NET 10 SDK, SQL Server LocalDB and [`sqlcmd`](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility).

1. Clone the repo and open `PassGO.sln` (NuGet packages restore on build).
2. Create the four databases (`CoreDB`, `IntegracionDB`, `CajaDB`, `WebDB`) and load test data:

   ```powershell
   powershell -ExecutionPolicy Bypass -File database\setup.ps1
   ```

   Re-run it to reset the data. Options: `-Server "localhost\SQLEXPRESS"` for another instance (also update the connection strings in `appsettings.json`, `Caja/app.config` and `Web/Web.config`), `-SkipSeed` for empty databases. Scripts live in [`database/`](database).
3. Set multiple startup projects: **Core**, **Integracion**, **ApiDispatcherr** and the channel to test (**Caja** or **Web**).

### Test credentials

All test data is fictitious.

| App | User | Password |
|---|---|---|
| CoreApplication (`admin` role only) and Caja | `admin` | `Admin123!` |
| Caja | `cajero` | `Cajero123!` |
| Web (log in with ID number) | `100000001` / `100000002` | `Prueba123!` |

### Default ports

Core `https://localhost:44341` (IIS Express) / `7061` · Integracion `7004` · CoreApplication `7222` · Web `44322`.
The Core URL used by Integracion is `CoreApiUrl` in `Integracion/appsettings.json`.

---

## Español

Sistema distribuido para gestionar solicitudes, pagos y entregas de pasaportes, construido en C# / .NET con una arquitectura en capas. Proyecto académico desarrollado en equipo de 4 personas.

### Proyectos

| Proyecto | Tipo | Función |
|---|---|---|
| **Core** | ASP.NET Core Web API | Núcleo del dominio: usuarios, empleados, solicitudes, pasaportes y tutores. Swagger. |
| **CoreApplication** | ASP.NET Core MVC | Administración interna: autenticación por cookies, panel y reportes. |
| **Integracion** | ASP.NET Core Web API | Capa intermedia que consumen los canales (Web y Caja); delega en Core. |
| **Caja** | Windows Forms | Ventanilla: solicitudes de adultos y menores, cobro, facturas PDF (iText), entregas y reportes. |
| **ApiDispatcherr** | Consola + NServiceBus | Procesa en segundo plano los comandos de Caja, con reintentos inmediatos y diferidos. |
| **Web** | ASP.NET Web Forms (.NET Fx 4.8) | Portal del ciudadano: registro, inicio de sesión, solicitud, renovación y consulta. |

**Tecnologías:** .NET 10 · .NET Framework 4.8 · EF Core 10 · SQL Server LocalDB · NServiceBus · Swagger · log4net · iText · Bootstrap

### Puesta en marcha

Requiere Windows, Visual Studio 2022+ (*Desarrollo de ASP.NET y web* + *Desarrollo de escritorio de .NET*), SDK de .NET 10, SQL Server LocalDB y [`sqlcmd`](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility).

1. Clonar el repositorio y abrir `PassGO.sln` (los paquetes NuGet se restauran al compilar).
2. Crear las cuatro bases de datos (`CoreDB`, `IntegracionDB`, `CajaDB`, `WebDB`) y cargar los datos de prueba:

   ```powershell
   powershell -ExecutionPolicy Bypass -File database\setup.ps1
   ```

   Se puede volver a ejecutar para restablecer los datos. Opciones: `-Server "localhost\SQLEXPRESS"` para otra instancia (ajustar también las cadenas de conexión en `appsettings.json`, `Caja/app.config` y `Web/Web.config`), `-SkipSeed` para bases vacías. Los scripts están en [`database/`](database).
3. Configurar varios proyectos de inicio: **Core**, **Integracion**, **ApiDispatcherr** y el canal a probar (**Caja** o **Web**).

### Credenciales de prueba

Todos los datos de prueba son ficticios.

| Aplicación | Usuario | Clave |
|---|---|---|
| CoreApplication (solo rol `admin`) y Caja | `admin` | `Admin123!` |
| Caja | `cajero` | `Cajero123!` |
| Web (se inicia sesión con la cédula) | `100000001` / `100000002` | `Prueba123!` |

### Puertos por defecto

Core `https://localhost:44341` (IIS Express) / `7061` · Integracion `7004` · CoreApplication `7222` · Web `44322`.
La URL de Core que usa Integracion es `CoreApiUrl` en `Integracion/appsettings.json`.
