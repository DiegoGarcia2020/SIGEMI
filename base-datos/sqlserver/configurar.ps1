<#
SIGEMI - Crea configuracion.json con las claves cifradas (A5, DA-06)

    .\configurar.ps1 -Base SIGEMI_DESARROLLO -Servidor .\SQLEXPRESS

Pide las contraseñas de sigemi_app y sigemi_admin y las cifra con DPAPI: el archivo
solo sirve en esta computadora. No comprueba la conexión; eso lo hace SIGEMI al abrirse.
#>
param(
    [string]$Servidor = '.\SQLEXPRESS',
    [string]$Base = 'SIGEMI_DESARROLLO',
    [string]$NombreLocal = 'Minimarket',
    [string]$CarpetaRespaldos = 'C:\SIGEMI\respaldos',
    [string]$Destino = (Join-Path $PSScriptRoot '..\..\SIGEMI\configuracion.json')
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Security

function Get-ClaveCifrada([string]$Variable, [string]$Cuenta) {
    $clave = [Environment]::GetEnvironmentVariable($Variable)
    if (-not $clave) {
        $segura = Read-Host -Prompt "Contraseña de $Cuenta" -AsSecureString
        $clave = [Net.NetworkCredential]::new('', $segura).Password
    }
    $bytes = [Text.Encoding]::UTF8.GetBytes($clave)
    $cifrada = [Security.Cryptography.ProtectedData]::Protect($bytes, $null, 'LocalMachine')
    return [Convert]::ToBase64String($cifrada)
}

$configuracion = [ordered]@{
    Servidor          = $Servidor
    BaseDatos         = $Base
    NombreLocal       = $NombreLocal
    CarpetaRespaldos  = $CarpetaRespaldos
    ClaveAppCifrada   = Get-ClaveCifrada 'SIGEMI_APP_CLAVE' 'sigemi_app'
    ClaveAdminCifrada = Get-ClaveCifrada 'SIGEMI_ADMIN_CLAVE' 'sigemi_admin'
}
[IO.File]::WriteAllText([IO.Path]::GetFullPath($Destino), ($configuracion | ConvertTo-Json))
Write-Host "Se creó $([IO.Path]::GetFullPath($Destino))"
