# SIGEMI

Sistema de ventas e inventario para un minimarket. Aplicación de escritorio en C# 14 con .NET 10, Windows Forms y SQL Server 2022 Express.

## Proyectos

| Carpeta | Contenido |
|---|---|
| `SIGEMI` | Formularios de los ocho módulos y ventanas auxiliares |
| `SIGEMI.Negocio` | Servicios: reglas de negocio, permisos y transacciones |
| `SIGEMI.Datos` | DAO y conexión con SQL Server |
| `SIGEMI.Entidades` | Entidades, DTO, configuración y registro de errores |
| `SIGEMI.Pruebas` | Pruebas con MSTest |
| `base-datos/sqlserver` | Scripts de la base (A12) y de configuración |

## Instalar para desarrollar

Hace falta .NET 10 SDK, Visual Studio 2026 y [SQL Server 2022 Express](https://www.microsoft.com/en-us/download/details.aspx?id=108838). El enlace general de Microsoft descarga la versión 2025, que no sirve: sus respaldos no se pueden abrir en la 2022 (A5, 2.9). Al instalarlo, elegir **Personalizado**, instancia con nombre `SIGEMI` y **modo mixto**.

En PowerShell, desde `base-datos\sqlserver`:

```powershell
.\instalar_base.ps1 -Servidor .\SIGEMI -Base SIGEMI_DESARROLLO -DatosPrueba
.\configurar.ps1 -Servidor .\SIGEMI -Base SIGEMI_DESARROLLO
New-Item -ItemType Directory -Force C:\SIGEMI\respaldos
icacls C:\SIGEMI\respaldos /grant 'NT Service\MSSQL$SIGEMI:(OI)(CI)M'
```

El primero crea la base y pide las contraseñas nuevas de `sigemi_admin` y `sigemi_app`. El segundo pide esas mismas contraseñas y crea `SIGEMI\configuracion.json`, cifrado para esa computadora; no se sube a Git. Los scripts piden las contraseñas en distinto orden: el primero empieza por `sigemi_admin` y el segundo, por `sigemi_app`. Las dos últimas líneas dejan que SQL Server escriba los respaldos.

Si la base se instaló antes del 29/12/2026, hay que aplicar una vez el cambio del reporte de inventario. No modifica datos:

```powershell
sqlcmd -S .\SIGEMI -d SIGEMI_DESARROLLO -E -C -I -b -i .\10_SIGEMI_Cambio_Inventario.sql
```

## Ejecutar

Abrir `SIGEMI.slnx`, elegir `SIGEMI` como proyecto de inicio y pulsar F5. Los usuarios de la base de desarrollo son `admin.prueba` y `cajero.prueba`, con la contraseña `Prueba2026`. En una base sin usuarios, SIGEMI pide crear la contraseña de `admin`.

Los errores inesperados quedan en `C:\ProgramData\SIGEMI\errores.log`.

## Probar

Las pruebas usan una instancia aparte de LocalDB, no la base de desarrollo:

```powershell
.\base-datos\sqlserver\preparar_pruebas.ps1
dotnet test SIGEMI.Pruebas -p:CollectCoverage=true "-p:Include=[SIGEMI.Negocio]SIGEMI.Negocio.*Service" -p:Threshold=70 -p:ThresholdType=line -p:ThresholdStat=total
.\base-datos\sqlserver\preparar_pruebas.ps1 -Quitar
```

Para probar en otro servidor se definen las variables `SIGEMI_PRUEBAS_SERVIDOR`, `SIGEMI_PRUEBAS_CARPETA`, `SIGEMI_APP_CLAVE` y `SIGEMI_ADMIN_CLAVE`, y se crea ahí la base `SIGEMI_PRUEBAS` con `instalar_base.ps1`. La carpeta debe permitir que SQL Server escriba.

La orden falla si los servicios quedan por debajo del 70 % de líneas cubiertas.
