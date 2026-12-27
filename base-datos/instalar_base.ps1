<#
SIGEMI - Artefacto 12: instala la base de datos en PostgreSQL 18 (v1.0)

Base definitiva:           .\instalar_base.ps1
Base de desarrollo:        .\instalar_base.ps1 -Base sigemi_desarrollo -DatosPrueba
Con 12 meses de ventas:    .\instalar_base.ps1 -Base sigemi_desarrollo -DatosPrueba -DatosVolumen

Pide las contraseñas en pantalla y no las guarda en ningún archivo.
No borra nada: si la base ya existe, se detiene.
#>
param(
    [ValidatePattern('^[a-z][a-z0-9_]{0,62}$')][string]$Base = 'sigemi',
    [string]$Servidor = 'localhost',
    [int]$Puerto = 5432,
    [string]$Superusuario = 'postgres',
    [string]$CarpetaPostgres = 'C:\Program Files\PostgreSQL\18\bin',
    [switch]$DatosPrueba,
    [switch]$DatosVolumen
)
$ErrorActionPreference = 'Stop'
$psql = Join-Path $CarpetaPostgres 'psql.exe'
if (-not (Test-Path $psql)) { throw "No se encontró psql.exe en $CarpetaPostgres. Indique la carpeta con -CarpetaPostgres." }
if ($Base -eq 'sigemi' -and ($DatosPrueba -or $DatosVolumen)) { throw 'Los datos de prueba no se cargan en la base definitiva. Use -Base sigemi_desarrollo.' }
if ($DatosVolumen -and -not $DatosPrueba) { throw 'Los datos de volumen necesitan también -DatosPrueba.' }

function Get-Clave([string]$Variable, [string]$Mensaje) {
    $valor = [Environment]::GetEnvironmentVariable($Variable)
    if ($valor) { return $valor }
    $segura = Read-Host -Prompt $Mensaje -AsSecureString
    return [Net.NetworkCredential]::new('', $segura).Password
}

function Invoke-Script([string]$Usuario, [string]$Clave, [string]$BaseDestino, [string]$Archivo) {
    Write-Host "  $Archivo"
    $env:PGPASSWORD = $Clave
    & $psql -X -q -h $Servidor -p $Puerto -U $Usuario -d $BaseDestino -v ON_ERROR_STOP=1 -v "base=$Base" -f (Join-Path $PSScriptRoot $Archivo)
    if ($LASTEXITCODE -ne 0) { throw "Falló $Archivo. La instalación se detuvo; revise el mensaje anterior." }
}

$anteriores = @{}
foreach ($v in 'PGPASSWORD', 'PGCLIENTENCODING', 'SIGEMI_ADMIN_CLAVE', 'SIGEMI_APP_CLAVE') { $anteriores[$v] = [Environment]::GetEnvironmentVariable($v) }
try {
    $env:PGCLIENTENCODING = 'UTF8'
    $claveSuper = Get-Clave 'SIGEMI_SUPER_CLAVE' "Contraseña de $Superusuario"
    $claveAdmin = Get-Clave 'SIGEMI_ADMIN_CLAVE' 'Contraseña para sigemi_admin (12 caracteres o más)'
    $claveApp = Get-Clave 'SIGEMI_APP_CLAVE' 'Contraseña para sigemi_app (12 caracteres o más)'
    if ($claveAdmin.Length -lt 12 -or $claveApp.Length -lt 12) { throw 'Las contraseñas de sigemi_admin y sigemi_app deben tener 12 caracteres o más.' }
    if ($claveAdmin -ceq $claveApp) { throw 'Las contraseñas de sigemi_admin y sigemi_app deben ser distintas.' }

    Write-Host "Instalando la base $Base en ${Servidor}:$Puerto"
    $env:SIGEMI_ADMIN_CLAVE = $claveAdmin
    $env:SIGEMI_APP_CLAVE = $claveApp
    Invoke-Script $Superusuario $claveSuper 'postgres' '00_SIGEMI_Roles_y_Base.sql'
    foreach ($a in '01_SIGEMI_DDL.sql', '02_SIGEMI_PLpgSQL.sql', '04_SIGEMI_Permisos.sql', '05_SIGEMI_Datos_Iniciales.sql') {
        Invoke-Script 'sigemi_admin' $claveAdmin $Base $a
    }
    if ($DatosPrueba) { Invoke-Script 'sigemi_admin' $claveAdmin $Base '06_SIGEMI_Datos_Prueba.sql' }
    if ($DatosPrueba) { Invoke-Script 'sigemi_app' $claveApp $Base '08_SIGEMI_Pruebas_Permisos.sql' }
    if ($DatosVolumen) { Invoke-Script 'sigemi_admin' $claveAdmin $Base '09_SIGEMI_Datos_Volumen.sql' }
    Invoke-Script 'sigemi_admin' $claveAdmin $Base '07_SIGEMI_Verificacion.sql'
    Write-Host "La base $Base quedó instalada y verificada."
}
finally {
    foreach ($v in $anteriores.Keys) { [Environment]::SetEnvironmentVariable($v, $anteriores[$v]) }
}
