<#
.SYNOPSIS
    Crea las bases de datos de PassGO y carga los datos de prueba.

.DESCRIPTION
    - CoreDB e IntegracionDB: se crean con las migraciones de EF Core.
    - CajaDB (base local de Caja): database/schema.sql + database/caja-procedimientos.sql.
    - WebDB (base local de Web):   database/web-schema.sql.
    - Datos de prueba: database/seed.sql en CoreDB, IntegracionDB y CajaDB.
    Se puede ejecutar varias veces: no duplica tablas y el seed borra y vuelve a cargar los datos.

.PARAMETER Server
    Instancia de SQL Server. Por defecto, LocalDB.

.PARAMETER SkipSeed
    Crea las bases sin cargar datos de prueba.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File database\setup.ps1

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File database\setup.ps1 -Server "localhost\SQLEXPRESS"
#>
param(
    [string]$Server = "(localdb)\MSSQLLocalDB",
    [switch]$SkipSeed
)

$ErrorActionPreference = "Stop"
$root = Split-Path $PSScriptRoot -Parent
$sql  = $PSScriptRoot

function Invoke-Step([string]$descripcion, [scriptblock]$accion) {
    Write-Host "`n==> $descripcion" -ForegroundColor Cyan
    & $accion
    if ($LASTEXITCODE -ne 0) { throw "Falló: $descripcion (código $LASTEXITCODE)" }
}

function Invoke-Sql([string]$base, [string]$archivo) {
    sqlcmd -S $Server -E -C -d $base -b -f 65001 -i (Join-Path $sql $archivo)
}

function Invoke-SqlQuery([string]$base, [string]$consulta) {
    sqlcmd -S $Server -E -C -d $base -b -h -1 -W -Q "SET NOCOUNT ON; $consulta"
}

# Requisitos
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw "No se encontró el SDK de .NET. Instala .NET 10: https://dotnet.microsoft.com/download" }
if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) { throw "No se encontró sqlcmd. Instálalo: https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility" }
if ($Server -like "(localdb)*") {
    sqllocaldb start $Server.Split('\')[-1] | Out-Null
}

Push-Location $root
try {
    # 1. Bases de las APIs, con migraciones de EF Core
    Invoke-Step "Restaurando herramientas de .NET (dotnet-ef)" { dotnet tool restore }

    $apis = @(
        @{ Proyecto = "Core";        Base = "CoreDB" },
        @{ Proyecto = "Integracion"; Base = "IntegracionDB" }
    )
    foreach ($a in $apis) {
        $conexion = "Data Source=$Server;Database=$($a.Base);Trusted_Connection=True;TrustServerCertificate=True;"
        Invoke-Step "Aplicando migraciones en $($a.Base)" {
            dotnet ef database update --project $a.Proyecto --connection $conexion
        }
    }

    # 2. Bases locales de Caja y Web, con scripts SQL
    $locales = @(
        @{ Base = "CajaDB"; Esquema = @("schema.sql"); Siempre = @("caja-procedimientos.sql") },
        @{ Base = "WebDB";  Esquema = @("web-schema.sql"); Siempre = @() }
    )
    foreach ($l in $locales) {
        Invoke-Step "Creando $($l.Base)" {
            Invoke-SqlQuery "master" "IF DB_ID('$($l.Base)') IS NULL CREATE DATABASE [$($l.Base)];"
        }
        $existe = (Invoke-SqlQuery $l.Base "SELECT CASE WHEN OBJECT_ID('dbo.Solicitud') IS NULL THEN 0 ELSE 1 END;").Trim()
        if ($existe -eq "0") {
            foreach ($archivo in $l.Esquema) {
                Invoke-Step "Creando tablas en $($l.Base) ($archivo)" { Invoke-Sql $l.Base $archivo }
            }
        } else {
            Write-Host "    Las tablas de $($l.Base) ya existen."
        }
        foreach ($archivo in $l.Siempre) {
            Invoke-Step "Actualizando $($l.Base) ($archivo)" { Invoke-Sql $l.Base $archivo }
        }
    }

    # 3. Datos de prueba
    if (-not $SkipSeed) {
        foreach ($base in "CoreDB", "IntegracionDB", "CajaDB") {
            Invoke-Step "Cargando datos de prueba en $base" { Invoke-Sql $base "seed.sql" }
        }
    }

    Write-Host "`nListo. Bases de datos creadas en $Server : CoreDB, IntegracionDB, CajaDB y WebDB." -ForegroundColor Green
    if (-not $SkipSeed) {
        Write-Host "Credenciales de prueba:"
        Write-Host "  CoreApplication / Caja : admin / Admin123!"
        Write-Host "  Caja                   : cajero / Cajero123!"
        Write-Host "  Web (cédula / clave)   : 100000001 / Prueba123!"
    }
}
finally {
    Pop-Location
}
