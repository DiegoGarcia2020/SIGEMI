<#
SIGEMI - Artefacto 9: pruebas de concurrencia C1 a C8 (version 2.0)
Ejecutar después de 03_SIGEMI_Pruebas.sql, en la misma base de pruebas:
  .\03_SIGEMI_Concurrencia.ps1 -Servidor .\SQLEXPRESS -Base SIGEMI_PRUEBAS

Usa dos conexiones reales. S1 hace su operación y no confirma; S2 intenta la
operación que compite. Se comprueba que S2 espera justamente a S1 y el
resultado que queda después de que S1 confirma.
#>
param([Parameter(Mandatory)][string]$Servidor, [Parameter(Mandatory)][string]$Base)
$ErrorActionPreference = 'Stop'
if ($Base -eq 'SIGEMI_DB') { throw 'Las pruebas no se ejecutan en la base definitiva.' }

function New-Conexion {
    $c = New-Object System.Data.SqlClient.SqlConnection "Server=$Servidor;Database=$Base;Integrated Security=true;TrustServerCertificate=true;Pooling=false"
    $c.Open(); $c
}
$s1 = New-Conexion; $s2 = New-Conexion; $vigia = New-Conexion

function New-Comando($Conexion, [string]$Sql) { $k = $Conexion.CreateCommand(); $k.CommandText = $Sql; $k.CommandTimeout = 30; $k }
function Invoke-Sql($Conexion, [string]$Sql) { (New-Comando $Conexion $Sql).ExecuteScalar() }
$pidS1 = Invoke-Sql $s1 'SELECT @@SPID'; $pidS2 = Invoke-Sql $s2 'SELECT @@SPID'

function Test-Condicion([string]$Caso, [bool]$Condicion) {
    if (-not $Condicion) { throw "FALLA  $Caso" }
    Write-Output "OK     $Caso"
}
# Lanza la operación de S2, comprueba que espera a S1, confirma S1 y devuelve el error de S2 o su resultado
function Invoke-Competencia([string]$Caso, [string]$Sql) {
    $tarea = (New-Comando $s2 $Sql).ExecuteScalarAsync()
    $espera = $false
    foreach ($i in 1..50) {
        if ((Invoke-Sql $vigia "SELECT COUNT(*) FROM sys.dm_exec_requests WHERE session_id = $pidS2 AND blocking_session_id = $pidS1") -eq 1) { $espera = $true; break }
        Start-Sleep -Milliseconds 100
    }
    [void](Invoke-Sql $s1 'COMMIT')
    $script:error2 = ''; $script:valor2 = $null
    try { $script:valor2 = $tarea.GetAwaiter().GetResult() } catch { $script:error2 = $_.Exception.GetBaseException().Message }
    [void](Invoke-Sql $s2 'IF @@TRANCOUNT > 0 AND XACT_STATE() = -1 ROLLBACK')
    Test-Condicion "$Caso`: S2 espera el bloqueo de S1" $espera
}
function New-Caja { Invoke-Sql $s1 'INSERT INTO dbo.caja (id_usuario_apertura, monto_inicial) VALUES (2, 10.00); SELECT CAST(SCOPE_IDENTITY() AS INT)' }
function Get-SqlVenta([int]$Caja) {
    "DECLARE @l dbo.tipo_linea_venta, @v INT; INSERT INTO @l VALUES (1, 2, 0.50, 0.30);
     EXEC dbo.usp_venta_registrar @id_caja = $Caja, @id_usuario = 2, @total_venta = 1.00, @forma_pago = 'EFECTIVO', @monto_recibido = 1.00, @lineas = @l, @id_venta = @v OUTPUT; SELECT @v;"
}
try {
    # C1: se confirma una venta mientras se cierra la caja (venta primero)
    $caja = New-Caja
    [void](Invoke-Sql $s1 ('BEGIN TRANSACTION; ' + (Get-SqlVenta $caja)))
    Invoke-Competencia 'C1 venta en curso, cierre de caja' "SET XACT_ABORT ON; BEGIN TRANSACTION; EXEC dbo.usp_caja_cerrar $caja, 1, 11; COMMIT;"
    Test-Condicion 'C1 el efectivo esperado incluye la venta confirmada durante el cierre' ($error2 -eq '' -and (Invoke-Sql $vigia "SELECT efectivo_esperado FROM dbo.caja WHERE id_caja = $caja") -eq 11)

    # C2: se cierra la caja mientras llega una venta (cierre primero)
    $caja = New-Caja
    [void](Invoke-Sql $s1 "BEGIN TRANSACTION; EXEC dbo.usp_caja_cerrar $caja, 1, 10;")
    Invoke-Competencia 'C2 cierre en curso, venta' ('SET XACT_ABORT ON; BEGIN TRANSACTION; ' + (Get-SqlVenta $caja) + ' COMMIT;')
    Test-Condicion 'C2 la venta que llega durante el cierre se rechaza' ($error2 -like '*no esta abierta*' -and (Invoke-Sql $vigia "SELECT COUNT(*) FROM dbo.venta WHERE id_caja = $caja") -eq 0)

    # C3: se anula una venta mientras se cierra la caja (anulación primero)
    $caja = New-Caja
    $venta = Invoke-Sql $s1 ('BEGIN TRANSACTION; ' + (Get-SqlVenta $caja) + ' COMMIT;')
    [void](Invoke-Sql $s1 "BEGIN TRANSACTION; EXEC dbo.usp_venta_anular $venta, 1, N'Error de cobro';")
    Invoke-Competencia 'C3 anulacion en curso, cierre de caja' "SET XACT_ABORT ON; BEGIN TRANSACTION; EXEC dbo.usp_caja_cerrar $caja, 1, 10; COMMIT;"
    Test-Condicion 'C3 el efectivo esperado no incluye la venta anulada durante el cierre' ($error2 -eq '' -and (Invoke-Sql $vigia "SELECT efectivo_esperado FROM dbo.caja WHERE id_caja = $caja") -eq 10)

    # C4: se cierra la caja mientras se anula una venta (cierre primero)
    $caja = New-Caja
    $venta = Invoke-Sql $s1 ('BEGIN TRANSACTION; ' + (Get-SqlVenta $caja) + ' COMMIT;')
    [void](Invoke-Sql $s1 "BEGIN TRANSACTION; EXEC dbo.usp_caja_cerrar $caja, 1, 11;")
    Invoke-Competencia 'C4 cierre en curso, anulacion' "SET XACT_ABORT ON; BEGIN TRANSACTION; EXEC dbo.usp_venta_anular $venta, 1, N'Error'; COMMIT;"
    Test-Condicion 'C4 la anulacion que llega durante el cierre se rechaza' ($error2 -like '*caja cerrada*' -and (Invoke-Sql $vigia "SELECT estado_venta FROM dbo.venta WHERE id_venta = $venta") -eq 'CONFIRMADA' -and (Invoke-Sql $vigia "SELECT efectivo_esperado FROM dbo.caja WHERE id_caja = $caja") -eq 11)

    # C5: dos administradores se desactivan entre sí al mismo tiempo
    [void](Invoke-Sql $s1 "INSERT INTO dbo.usuario (id_rol, nombre_usuario, nombre_completo, contrasena_hash) SELECT id_rol, 'admin2', N'Segundo administrador', REPLICATE('x', 60) FROM dbo.rol WHERE nombre_rol = 'ADMINISTRADOR'")
    [void](Invoke-Sql $s1 "BEGIN TRANSACTION; UPDATE dbo.usuario SET activo = 0 WHERE nombre_usuario = 'admin2';")
    Invoke-Competencia 'C5 desactivacion simultanea de administradores' "UPDATE dbo.usuario SET activo = 0 WHERE nombre_usuario = 'admin';"
    Test-Condicion 'C5 queda un administrador activo' ($error2 -like '*ultimo administrador*' -and (Invoke-Sql $vigia "SELECT COUNT(*) FROM dbo.usuario u JOIN dbo.rol r ON r.id_rol = u.id_rol WHERE r.nombre_rol = 'ADMINISTRADOR' AND u.activo = 1") -eq 1)

    # C6: dos cambios simultáneos de paquete que formarían una cadena de dos niveles
    [void](Invoke-Sql $s1 "INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta) VALUES (2, '7869001', N'Chicle suelto', 0.05, 0.10), (2, '7869002', N'Chicle caja x20', 0.90, 1.50), (2, '7869003', N'Chicle display x10', 8.50, 12.00)")
    [void](Invoke-Sql $s1 "BEGIN TRANSACTION; UPDATE dbo.producto SET id_producto_paquete = (SELECT id_producto FROM dbo.producto WHERE codigo_barras = '7869002'), unidades_por_paquete = 20 WHERE codigo_barras = '7869001';")
    Invoke-Competencia 'C6 cambios simultaneos de paquete' "UPDATE dbo.producto SET id_producto_paquete = (SELECT id_producto FROM dbo.producto WHERE codigo_barras = '7869003'), unidades_por_paquete = 10 WHERE codigo_barras = '7869002';"
    Test-Condicion 'C6 no se forma la cadena suelto, paquete, paquete' ($error2 -like '*ya es paquete*' -and (Invoke-Sql $vigia "SELECT COUNT(*) FROM dbo.producto WHERE codigo_barras = '7869002' AND id_producto_paquete IS NULL") -eq 1)

    # C7: dos ventas simultáneas de la última unidad
    [void](Invoke-Sql $s1 "INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock) VALUES (1, '7869004', N'Jugo 1 L', 1.00, 1.50, 1)")
    [void](Invoke-Sql $s1 "BEGIN TRANSACTION; UPDATE dbo.producto SET stock = stock - 1 WHERE codigo_barras = '7869004';")
    Invoke-Competencia 'C7 venta simultanea de la ultima unidad' "UPDATE dbo.producto SET stock = stock - 1 WHERE codigo_barras = '7869004';"
    Test-Condicion 'C7 la segunda venta no deja el stock negativo' ($error2 -like '*ck_producto_stock*' -and (Invoke-Sql $vigia "SELECT stock FROM dbo.producto WHERE codigo_barras = '7869004'") -eq 0)

    # C8: dos ingresos simultáneos del mismo producto (RF-11). Los dos bloquean primero el
    # producto (UPDLOCK), así S2 lee el costo que dejó S1 y queda registrado después
    $arroz = Invoke-Sql $s1 "INSERT INTO dbo.producto (id_categoria, codigo_barras, nombre_producto, costo, precio_venta, stock) VALUES (1, '7869005', N'Arroz 1 kg', 1.00, 1.80, 0); SELECT CAST(SCOPE_IDENTITY() AS INT)"
    $ingreso = "SET XACT_ABORT ON; BEGIN TRANSACTION;
        DECLARE @costo DECIMAL(10,2), @id INT, @hoy DATE = SYSDATETIME(), @l dbo.tipo_linea_ingreso;
        SELECT @costo = costo FROM dbo.producto WITH (UPDLOCK, REPEATABLEREAD) WHERE id_producto = $arroz;
        INSERT INTO @l VALUES ($arroz, 10, {0}, @costo);
        EXEC dbo.usp_ingreso_registrar 1, 1, '{1}', @hoy, 12.00, @l, @id_ingreso = @id OUTPUT;
        UPDATE dbo.producto SET stock = stock + 10, costo = {0} WHERE id_producto = $arroz;"
    $i1 = Invoke-Sql $s1 (($ingreso -f '1.20', 'C8-S1') + ' SELECT @id;')
    Invoke-Competencia 'C8 ingresos simultaneos del mismo producto' (($ingreso -f '1.30', 'C8-S2') + ' COMMIT; SELECT @id;')
    $i2 = $valor2
    Test-Condicion 'C8 S2 leyo el costo que dejo S1 ($1,20) y quedo registrado despues' ($error2 -eq '' -and (Invoke-Sql $vigia "SELECT d.costo_anterior FROM dbo.detalle_ingreso d WHERE d.id_ingreso = $i2") -eq 1.2 -and (Invoke-Sql $vigia "SELECT COUNT(*) FROM dbo.ingreso a JOIN dbo.ingreso b ON b.id_ingreso = $i2 AND (b.fecha_registro > a.fecha_registro OR (b.fecha_registro = a.fecha_registro AND b.id_ingreso > a.id_ingreso)) WHERE a.id_ingreso = $i1") -eq 1)
    Write-Output 'FIN    las 8 pruebas de concurrencia se cumplieron'
}
finally { $s1.Close(); $s2.Close(); $vigia.Close() }
