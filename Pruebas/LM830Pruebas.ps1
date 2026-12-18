
param(
  [string]$Bin = (Join-Path $PSScriptRoot '..\GUI\bin\Release'),
  [string]$Salida = (Join-Path $PSScriptRoot '..\..\Evidencia de pruebas')
)
$ErrorActionPreference = 'Stop'
$Bin = (Resolve-Path $Bin).Path
New-Item -ItemType Directory -Force $Salida | Out-Null
$Salida = (Resolve-Path $Salida).Path
Get-ChildItem $Bin -Filter *.dll | ForEach-Object { try { [void][Reflection.Assembly]::LoadFrom($_.FullName) } catch {} }
$gui = [Reflection.Assembly]::LoadFrom((Join-Path $Bin 'GUI.exe'))

$SERVIDOR = '(localdb)\MSSQLLocalDB'
$cfg = Join-Path $env:APPDATA 'LeMarchant\conexion.cfg'
$cfgOriginal = if (Test-Path $cfg) { Get-Content $cfg -Raw } else { $null }
$log = New-Object System.Collections.Generic.List[string]
$resultados = New-Object System.Collections.Generic.List[object]
$SM = [LM830Servicios.LM830SessionManager]::LM830Instance
function Salir { if ($SM.LM830Logueado()) { $SM.LM830Desloguear() } }
function Sesion([string]$u) { Salir; $SM.LM830Loguear($usuarios.LM830BuscarUsuarioPorUserName($u)) }
function Log([string]$t) { $log.Add($t); Write-Host $t }
function Prueba([string]$id, [string]$cu, [string]$caso, [string]$esperado, [scriptblock]$cuerpo) {
  try { $obtenido = & $cuerpo; $ok = ($obtenido -eq $esperado) } catch { $obtenido = 'Excepción: ' + $_.Exception.InnerException.Message; if (-not $_.Exception.InnerException) { $obtenido = 'Excepción: ' + $_.Exception.Message }; $ok = ($esperado -eq 'error') }
  if ($esperado -eq 'error' -and $obtenido -like 'Excepción:*') { $ok = $true }
  $estado = $(if ($ok) { 'OK' } else { 'FALLA' })
  $resultados.Add([pscustomobject]@{ Id = $id; CU = $cu; Caso = $caso; Esperado = $esperado; Obtenido = "$obtenido"; Estado = $estado })
  Log ("[{0}] {1} {2} | {3} | esperado: {4} | obtenido: {5}" -f $estado, $id, $cu, $caso, $esperado, $obtenido)
}

try {
  Log "Pruebas Le Marchant - $(Get-Date -Format 'dd/MM/yyyy HH:mm:ss') - equipo $env:COMPUTERNAME"
  $inst = New-Object LM830DAL.LM830InstalacionDAL
  if ($inst.LM830ExisteBase($SERVIDOR)) {
    $cn = New-Object Microsoft.Data.SqlClient.SqlConnection ([LM830DAL.LM830InstalacionDAL]::LM830CadenaConexion($SERVIDOR, 'master')); $cn.Open()
    $c = $cn.CreateCommand(); $c.CommandText = "ALTER DATABASE [LeMarchant_DB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [LeMarchant_DB]"; [void]$c.ExecuteNonQuery(); $cn.Close()
  }
  $inst.LM830CrearBase($SERVIDOR, (Join-Path $Bin 'BD\LeMarchant_DB.sql'))
  [LM830Servicios.LM830ConexionConfig]::LM830GuardarCadenaConexion([LM830DAL.LM830InstalacionDAL]::LM830CadenaConexion($SERVIDOR, 'LeMarchant_DB'))
  Log "Base de prueba creada en $SERVIDOR con el script del instalador."

  $usuarios = New-Object LM830BLL.LM830UsuarioBLL
  $clientes = New-Object LM830BLL.LM830RFN1.LM830ClienteBLL
  $lotes = New-Object LM830BLL.LM830RFN1.LM830LoteBLL
  $ventas = New-Object LM830BLL.LM830RFN1.LM830VentaBLL
  $productos = New-Object LM830BLL.LM830RFN1.LM830ProductoBLL
  $reclamos = New-Object LM830BLL.LM830RFN1.LM830ReclamoBLL
  $comprobantes = New-Object LM830BLL.LM830RFN1.LM830ComprobanteBLL
  $canjes = New-Object LM830BLL.LM830RFN2.LM830CanjeBLL
  $premios = New-Object LM830BLL.LM830RFN2.LM830PremioBLL
  $bitCambios = New-Object LM830BLL.LM830BitacoraCambios.LM830BitacoraCambiosBLL
  $dv = New-Object LM830BLL.LM830DigitoVerificadorBLL
  $inicio = Get-Date

  Prueba 'P01' 'CU-T02-002' 'Login con usuario y contraseña correctos (Maria12)' 'LM830Valido' { Salir; "$($usuarios.LM830Login('Maria12', '1234'))" }
  Prueba 'P02' 'CU-T02-002' 'Login con contraseña incorrecta' 'LM830ContraseñaIncorrecta' { Salir; "$($usuarios.LM830Login('vendedor', 'mala'))" }
  Prueba 'P03' 'CU-T02-002' 'Login del vendedor de prueba' 'LM830Valido' { Salir; "$($usuarios.LM830Login('vendedor', '1234'))" }
  Sesion 'vendedor'

  $dni = '45' + (Get-Random -Minimum 100000 -Maximum 999999)
  $malo = New-Object LM830BE.LM830RFN1.LM830Cliente; $malo.LM830Dni = '12ab'; $malo.LM830Nombre = 'Ana'; $malo.LM830Apellido = 'Gomez'; $malo.LM830Email = 'ana@mail.com'
  Prueba 'P04' 'CU-N01-002' 'Datos inválidos (DNI con letras)' 'False' { "$($clientes.LM830ValidarDatos($malo))" }
  $nuevo = New-Object LM830BE.LM830RFN1.LM830Cliente; $nuevo.LM830Dni = $dni; $nuevo.LM830Nombre = 'Prueba'; $nuevo.LM830Apellido = 'Automatica'; $nuevo.LM830Email = 'prueba@mail.com'; $nuevo.LM830Telefono = '11 4000-0000'
  Prueba 'P05' 'CU-N01-002' "Inscribir cliente nuevo (DNI $dni) en nivel Bronce" 'Bronce' { $clientes.LM830Registrar($nuevo); $clientes.LM830Buscar($dni).LM830Nivel.LM830Nombre }
  $repetido = New-Object LM830BE.LM830RFN1.LM830Cliente; $repetido.LM830Dni = $dni; $repetido.LM830Nombre = 'Otro'; $repetido.LM830Apellido = 'Cliente'; $repetido.LM830Email = 'otro@mail.com'
  Prueba 'P06' 'CU-N01-002' 'Inscribir un DNI ya registrado' 'error' { $clientes.LM830Registrar($repetido); 'se grabó' }
  Prueba 'P07' 'CU-T06-012' 'La bitácora de cambios guarda la versión INSERT del cliente nuevo' 'INSERT' { @($bitCambios.LM830ListarClientes($dni, (Get-Date).AddDays(-1), (Get-Date)))[0].LM830Operacion }

  $cli = $clientes.LM830Buscar($dni)
  Prueba 'P08' 'CU-N01-003' 'Saldo de un cliente recién inscripto' '0' { "$($lotes.LM830ConsultarSaldo($cli))" }

  $lista = @($productos.LM830Listar() | Sort-Object { -$_.LM830Precio })
  $ventas.LM830NuevaVenta($cli)
  foreach ($p in $lista[0..1]) { $d = New-Object LM830BE.LM830RFN1.LM830DetalleVenta; $d.LM830Producto = $p; $d.LM830Cantidad = 3; $ventas.LM830AgregarItem($d) }
  $venta = $ventas.LM830VentaActual
  $esperados = $ventas.LM830CalcularPuntos($venta, $cli)
  Prueba 'P09' 'CU-N01-001' "Venta de 2 productos x3 (total `$$($venta.LM830Total)) acredita los puntos calculados" "$esperados" { $ventas.LM830RegistrarVenta($venta); "$($venta.LM830PuntosAcreditados)" }
  Prueba 'P10' 'CU-N01-001' 'El comprobante tiene número de venta' 'True' { "$($venta.LM830NroComprobante -like 'V-*')" }
  Prueba 'P11' 'CU-N01-003' 'El saldo vigente queda igual a los puntos acreditados' "$esperados" { "$($lotes.LM830ConsultarSaldo($clientes.LM830Buscar($dni)))" }
  $vacia = New-Object LM830BE.LM830RFN1.LM830Venta
  Prueba 'P12' 'CU-N01-001' 'Cerrar una venta sin ítems' 'error' { $ventas.LM830RegistrarVenta($vacia); 'se grabó' }

  Prueba 'P13' 'CU-N01-004' 'Reclamar una compra que ya tiene puntos' 'False' { "$($reclamos.LM830Validar($ventas.LM830ObtenerPorNro($venta.LM830NroComprobante)))" }

  $comp = $comprobantes.LM830Armar($ventas.LM830ObtenerPorNro($venta.LM830NroComprobante))
  $json = Join-Path $Salida "Comprobante $($venta.LM830NroComprobante).json"; $xml = Join-Path $Salida "Comprobante $($venta.LM830NroComprobante).xml"; $pdf = Join-Path $Salida "Comprobante $($venta.LM830NroComprobante).pdf"
  Prueba 'P14' 'A03' 'Serializar el comprobante a JSON y volver a leerlo' "$($comp.LM830Total)" { $comprobantes.LM830Exportar($comp, $json); "$($comprobantes.LM830Importar($json).LM830Total)" }
  Prueba 'P15' 'A03' 'Serializar el comprobante a XML y volver a leerlo' "$($comp.LM830NroComprobante)" { $comprobantes.LM830Exportar($comp, $xml); "$($comprobantes.LM830Importar($xml).LM830NroComprobante)" }
  Prueba 'P16' 'A02' 'Generar el comprobante en PDF con iTextSharp' 'True' {
    $t = $gui.GetType('LM830GUI.LM830Comprobantes.LM830GeneradorPDF'); $m = $t.GetMethod('LM830ComprobanteVenta', [Reflection.BindingFlags]'Public,NonPublic,Static')
    [void]$m.Invoke($null, [object[]]@($comp.psobject.BaseObject, [string]$pdf)); "$((Test-Path $pdf) -and (Get-Item $pdf).Length -gt 1000)" }

  $rico = $null; foreach ($dniSeed in @('30111222', '28999888', '35444555', '99999999')) { $c2 = $clientes.LM830Buscar($dniSeed); if ($c2 -and $canjes.LM830SaldoDisponible($c2) -gt 0) { $rico = $c2; break } }
  if (-not $rico) { $rico = $clientes.LM830Buscar($dni) }
  $disp = $canjes.LM830SaldoDisponible($rico)
  $caro = @($premios.LM830Listar() | Where-Object { $_.LM830PuntosRequeridos -gt $disp -and $_.LM830Stock -gt 0 } | Select-Object -First 1)
  if ($caro) { Prueba 'P17' 'CU-N02-001' "Solicitar un premio de $($caro[0].LM830PuntosRequeridos) pts con saldo disponible $disp" 'error' { [void]$canjes.LM830RegistrarSolicitud($rico, $caro[0]); 'se registró' } }
  $alcanza = @($premios.LM830ListarCanjeables($disp) | Sort-Object LM830PuntosRequeridos)
  Prueba 'P18' 'CU-N02-002' 'Consultar premios canjeables solo lista premios que alcanzan' 'True' { "$(($alcanza | Where-Object { $_.LM830PuntosRequeridos -gt $disp }).Count -eq 0)" }
  if ($alcanza.Count -gt 0) {
    $premio = @($alcanza | Where-Object { $premios.LM830RequiereAutorizacion($_) } | Select-Object -First 1)
    $premio = $(if ($premio.Count) { $premio[0] } else { $alcanza[0] })
    $k = $null
    Prueba 'P19' 'CU-N02-001' "Registrar solicitud de canje de '$($premio.LM830Nombre)'" 'True' { $script:k = $canjes.LM830RegistrarSolicitud($rico, $premio); "$($script:k.LM830NroCanje -like 'C-*')" }
    if ("$($k.LM830Estado)" -eq 'LM830pendiente') {
      Sesion 'supervisor'
      Prueba 'P20' 'CU-N02-003' 'El supervisor autoriza el canje de alto valor' 'LM830autorizado' { $canjes.LM830Resolver($k, $true, $null); "$($k.LM830Estado)" }
      Sesion 'vendedor'
    }
    $antes = $canjes.LM830SaldoVigente($rico)
    Prueba 'P21' 'CU-N02-004' 'Entregar el premio descuenta los puntos del saldo' "$($antes - $k.LM830PuntosRequeridos)" { "$($canjes.LM830Entregar($k))" }
    Sesion 'supervisor'
    Prueba 'P22' 'CU-N02-005' 'Anular el canje sin motivo' 'error' { [void]$canjes.LM830Anular($canjes.LM830ObtenerPorNro($k.LM830NroCanje), ''); 'se anuló' }
    Prueba 'P23' 'CU-N02-005' 'Anular el canje reintegra los mismos puntos' "$($k.LM830PuntosRequeridos)" { "$($canjes.LM830Anular($canjes.LM830ObtenerPorNro($k.LM830NroCanje), 'Prueba automática: devolución del premio'))" }
    Prueba 'P24' 'CU-N02-005' 'Después de anular, el saldo vuelve al valor anterior' "$antes" { "$($canjes.LM830SaldoVigente($rico))" }
  }

  Prueba 'P25' 'CU-T06-010' 'Las operaciones quedaron registradas en la bitácora de eventos' 'True' {
    $ev = (New-Object LM830BLL.LM830BitacoraBLL).LM830FiltrarEventos('', '', '', '', '', $inicio.AddMinutes(-1), (Get-Date).AddMinutes(1), $null)
    "$(@($ev | Where-Object { $_.LM830Modulo -in @('Clientes', 'Ventas', 'Canjes') }).Count -ge 5)" }
  Prueba 'P26' 'CU-T08-015' 'Auditoría de dígitos verificadores después de todas las pruebas' '0' { "$(@($dv.LM830EjecutarAuditoriaDetalladaCompleta()).Count)" }
}
finally {
  if ($cfgOriginal -ne $null) { [IO.File]::WriteAllText($cfg, $cfgOriginal) } elseif (Test-Path $cfg) { Remove-Item $cfg }
  $ok = @($resultados | Where-Object { $_.Estado -eq 'OK' }).Count
  Log "Resultado: $ok de $($resultados.Count) pruebas OK."
  [IO.File]::WriteAllLines((Join-Path $Salida 'Log de pruebas.txt'), $log, (New-Object System.Text.UTF8Encoding $true))
  $resultados | Export-Csv (Join-Path $Salida 'Resultados de pruebas.csv') -NoTypeInformation -Encoding UTF8 -Delimiter ';'
}
