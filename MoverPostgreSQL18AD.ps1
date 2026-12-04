$ErrorActionPreference = 'Stop'

$serviceName = 'postgresql-x64-18'
$sourceData = 'C:\Program Files\PostgreSQL\18\data'
$targetRoot = 'D:\PostgreSQL\18'
$targetData = Join-Path $targetRoot 'data'
$targetPgCtl = 'C:\Program Files\PostgreSQL\18\bin\pg_ctl.exe'

$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = [Security.Principal.WindowsPrincipal]::new($identity)
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    throw 'Ejecuta este script en una ventana de PowerShell abierta como administrador.'
}

$service = Get-CimInstance Win32_Service -Filter "Name='$serviceName'"
if (-not $service) { throw "No se encontró el servicio $serviceName." }
if (-not (Test-Path -LiteralPath $sourceData)) { throw "No se encontró la carpeta origen: $sourceData" }
if (-not (Test-Path -LiteralPath $targetPgCtl)) { throw "No se encontró pg_ctl en $targetPgCtl. Verifica la instalación de PostgreSQL 18." }
if (Test-Path -LiteralPath $targetRoot) { throw "El destino $targetRoot ya existe; no se sobrescribió." }

$dataBytes = (Get-ChildItem -LiteralPath $sourceData -File -Recurse -Force | Measure-Object -Property Length -Sum).Sum
$freeBytes = (Get-CimInstance Win32_LogicalDisk -Filter "DeviceID='D:'").FreeSpace
if ($freeBytes -lt ($dataBytes * 2)) { throw 'No hay espacio libre suficiente en D: para copiar los datos con margen.' }

$newImagePath = '"C:\Program Files\PostgreSQL\18\bin\pg_ctl.exe" runservice -N "postgresql-x64-18" -D "D:\PostgreSQL\18\data" -w'
$serviceChanged = $false

try {
    Stop-Service -Name $serviceName
    $null = New-Item -ItemType Directory -Path $targetRoot

    & robocopy.exe $sourceData $targetData /E /COPY:DAT /DCOPY:DAT /R:2 /W:2
    if ($LASTEXITCODE -ge 8) { throw "Falló la copia de datos (robocopy código $LASTEXITCODE)." }

    & icacls.exe $targetData /grant 'NT AUTHORITY\NETWORK SERVICE:(OI)(CI)F' /T /C
    if ($LASTEXITCODE -ne 0) { throw "No se pudieron establecer permisos para el servicio (icacls código $LASTEXITCODE)." }

    & sc.exe config $serviceName "binPath= $newImagePath"
    if ($LASTEXITCODE -ne 0) { throw "No se pudo actualizar la ruta del servicio (sc código $LASTEXITCODE)." }
    $serviceChanged = $true

    Start-Service -Name $serviceName
    $deadline = (Get-Date).AddSeconds(30)
    do {
        Start-Sleep -Seconds 1
        $state = (Get-Service -Name $serviceName).Status
    } while ($state -ne 'Running' -and (Get-Date) -lt $deadline)
    if ($state -ne 'Running') { throw 'PostgreSQL no inició desde D: en 30 segundos.' }

    Write-Host "Traslado completado. PostgreSQL 18 usa $targetData."
    Write-Host "El directorio original se conservó en $sourceData."
}
catch {
    if ($serviceChanged) {
        & sc.exe config $serviceName "binPath= $($service.PathName)" | Out-Null
    }
    if ((Get-Service -Name $serviceName).Status -ne 'Running') {
        Start-Service -Name $serviceName -ErrorAction SilentlyContinue
    }
    throw
}
