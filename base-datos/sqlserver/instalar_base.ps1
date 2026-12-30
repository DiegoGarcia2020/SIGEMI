<#
SIGEMI - Artefacto 12: instala la base de datos en SQL Server 2022 (v2.0)

Base definitiva:           .\instalar_base.ps1
Base de desarrollo:        .\instalar_base.ps1 -Base SIGEMI_DESARROLLO -DatosPrueba
Con 12 meses de ventas:    .\instalar_base.ps1 -Base SIGEMI_DESARROLLO -DatosPrueba -DatosVolumen
Otra instancia:            .\instalar_base.ps1 -Servidor .\SQLEXPRESS01

Se ejecuta con una cuenta de Windows que administre SQL Server. Pide las
contraseñas de sigemi_admin y sigemi_app en pantalla y no las guarda.
No borra nada: si la base ya existe, se detiene.
#>
param(
    [ValidatePattern('^[A-Za-z][A-Za-z0-9_]{0,62}$')][string]$Base = 'SIGEMI_DB',
    [string]$Servidor = '.\SQLEXPRESS',
    [switch]$DatosPrueba,
    [switch]$DatosVolumen
)
$ErrorActionPreference = 'Stop'
if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) { throw 'No se encontró sqlcmd. Se instala con las herramientas de línea de comandos de SQL Server.' }
if ($Base -eq 'SIGEMI_DB' -and ($DatosPrueba -or $DatosVolumen)) { throw 'Los datos de prueba no se cargan en la base definitiva. Use -Base SIGEMI_DESARROLLO.' }
if ($DatosVolumen -and -not $DatosPrueba) { throw 'Los datos de volumen necesitan también -DatosPrueba.' }

function Get-Clave([string]$Variable, [string]$Mensaje) {
    $valor = [Environment]::GetEnvironmentVariable($Variable)
    if ($valor) { return $valor }
    $segura = Read-Host -Prompt $Mensaje -AsSecureString
    return [Net.NetworkCredential]::new('', $segura).Password
}

# Sin usuario entra con la cuenta de Windows. La clave va en una variable de entorno, no en la línea de comandos
function Invoke-Script([string]$Archivo, [string]$BaseDestino, [string]$Usuario, [string]$Clave) {
    Write-Host "  $Archivo"
    [string[]]$cuenta = if ($Usuario) { $env:SQLCMDPASSWORD = $Clave; @('-U', $Usuario) } else { @('-E') }
    & sqlcmd -S $Servidor -d $BaseDestino @cuenta -C -b -I -f 65001 -h -1 -W -l 15 -v "BASE=$Base" -i (Join-Path $PSScriptRoot $Archivo)
    if ($LASTEXITCODE -ne 0) { throw "Falló $Archivo. La instalación se detuvo; revise el mensaje anterior." }
}

$anteriores = @{}
foreach ($v in 'SQLCMDPASSWORD', 'SIGEMI_ADMIN_CLAVE', 'SIGEMI_APP_CLAVE') { $anteriores[$v] = [Environment]::GetEnvironmentVariable($v) }
try {
    $claveAdmin = Get-Clave 'SIGEMI_ADMIN_CLAVE' 'Contraseña para sigemi_admin (12 caracteres o más)'
    $claveApp = Get-Clave 'SIGEMI_APP_CLAVE' 'Contraseña para sigemi_app (12 caracteres o más)'
    if ($claveAdmin.Length -lt 12 -or $claveApp.Length -lt 12) { throw 'Las contraseñas de sigemi_admin y sigemi_app deben tener 12 caracteres o más.' }
    if ($claveAdmin -ceq $claveApp) { throw 'Las contraseñas de sigemi_admin y sigemi_app deben ser distintas.' }

    Write-Host "Instalando la base $Base en $Servidor"
    # Dentro del script SQL una comilla simple se escribe doble
    $env:SIGEMI_ADMIN_CLAVE = $claveAdmin.Replace("'", "''")
    $env:SIGEMI_APP_CLAVE = $claveApp.Replace("'", "''")
    Invoke-Script '00_SIGEMI_Cuentas_y_Base.sql' 'master'
    foreach ($a in '01_SIGEMI_DDL.sql', '02_SIGEMI_Programacion.sql', '04_SIGEMI_Permisos.sql', '05_SIGEMI_Datos_Iniciales.sql') {
        Invoke-Script $a $Base 'sigemi_admin' $claveAdmin
    }
    if ($DatosPrueba) { Invoke-Script '06_SIGEMI_Datos_Prueba.sql' $Base 'sigemi_admin' $claveAdmin }
    if ($DatosPrueba) { Invoke-Script '08_SIGEMI_Pruebas_Permisos.sql' $Base 'sigemi_app' $claveApp }
    if ($DatosVolumen) { Invoke-Script '09_SIGEMI_Datos_Volumen.sql' $Base 'sigemi_admin' $claveAdmin }
    Invoke-Script '07_SIGEMI_Verificacion.sql' $Base 'sigemi_admin' $claveAdmin
    Write-Host "La base $Base quedó instalada y verificada."
}
finally {
    foreach ($v in $anteriores.Keys) { [Environment]::SetEnvironmentVariable($v, $anteriores[$v]) }
}
