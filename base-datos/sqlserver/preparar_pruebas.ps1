<#
SIGEMI - Prepara la base de las pruebas de MSTest (A13, E62)

    .\preparar_pruebas.ps1            crea la instancia LocalDB SigemiPruebas y la base SIGEMI_PRUEBAS
    .\preparar_pruebas.ps1 -Quitar    elimina la instancia

Usa una instancia aparte: no toca las bases de trabajo. Las claves son solo para esta instancia de pruebas.
#>
param([switch]$Quitar)
$ErrorActionPreference = 'Stop'
$instancia = 'SigemiPruebas'

if ((& sqllocaldb info) -contains $instancia) {
    & sqllocaldb stop $instancia -k | Out-Null
    & sqllocaldb delete $instancia | Out-Null
}
# LocalDB no borra los archivos de las bases: sin esto, la base no se puede crear otra vez
Get-ChildItem $env:USERPROFILE -Filter 'SIGEMI_PRUEBAS*' -File |
    Where-Object { $_.Extension -in '.mdf', '.ldf', '.foto' } | Remove-Item
if ($Quitar) { return }

& sqllocaldb create $instancia -s
if ($LASTEXITCODE -ne 0) { throw 'No se pudo crear la instancia LocalDB. Instale SQL Server Express LocalDB.' }
$env:SIGEMI_ADMIN_CLAVE = 'Clave_Admin_Prueba_1'
$env:SIGEMI_APP_CLAVE = 'Clave_App_Prueba_2'
try {
    & (Join-Path $PSScriptRoot 'instalar_base.ps1') -Base SIGEMI_PRUEBAS -Servidor "(localdb)\$instancia"
}
finally {
    Remove-Item Env:SIGEMI_ADMIN_CLAVE, Env:SIGEMI_APP_CLAVE
}
