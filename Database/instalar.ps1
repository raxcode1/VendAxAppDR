<#
.SYNOPSIS
    Instala la base de datos de VendAxAppDR.
.DESCRIPTION
    Crea la base si no existe, las tablas que falten, los datos de demostración
    (opcionales) y el usuario administrador con la clave que usted elija.
    Se puede repetir: no borra datos ni cambia usuarios existentes.
.EXAMPLE
    .\instalar.ps1
.EXAMPLE
    .\instalar.ps1 -Servidor "SERVIDOR\SQLEXPRESS" -SinDatosDemo
#>
[CmdletBinding()]
param(
    [string]$Servidor = '.\SQLEXPRESS',
    [string]$BaseDatos = 'DBPOSS',
    [string]$Usuario = 'admin',
    [Security.SecureString]$Clave,
    [switch]$SinDatosDemo
)
$ErrorActionPreference = 'Stop'

function Open-Conexion([string]$catalogo) {
    $b = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
    $b['Data Source'] = $Servidor
    $b['Initial Catalog'] = $catalogo
    $b['Integrated Security'] = $true
    $b['Encrypt'] = $true
    $b['TrustServerCertificate'] = $true
    $b['Pooling'] = $false
    $c = New-Object System.Data.SqlClient.SqlConnection $b.ConnectionString
    $c.Open()
    $c
}

function Invoke-Sql($cn, [string]$sql, [hashtable]$parametros = @{}) {
    $cmd = $cn.CreateCommand()
    $cmd.CommandText = $sql
    $cmd.CommandTimeout = 120
    foreach ($k in $parametros.Keys) { [void]$cmd.Parameters.AddWithValue($k, $parametros[$k]) }
    $cmd.ExecuteScalar()
}

function Invoke-Archivo($cn, [string]$nombre) {
    Write-Host "Ejecutando $nombre ..."
    $texto = [IO.File]::ReadAllText((Join-Path $PSScriptRoot $nombre))
    foreach ($lote in [regex]::Split($texto, '(?im)^\s*GO\s*$')) {
        if ($lote.Trim()) { [void](Invoke-Sql $cn $lote) }
    }
}

$cn = Open-Conexion 'master'
try {
    [void](Invoke-Sql $cn 'IF DB_ID(@n) IS NULL BEGIN DECLARE @s nvarchar(300) = N''CREATE DATABASE '' + QUOTENAME(@n); EXEC (@s); END' @{ '@n' = $BaseDatos })
} finally { $cn.Dispose() }

$cn = Open-Conexion $BaseDatos
try {
    Invoke-Archivo $cn '01_esquema.sql'
    if (-not $SinDatosDemo) { Invoke-Archivo $cn '02_datos_demo.sql' }

    if ((Invoke-Sql $cn 'SELECT COUNT(*) FROM dbo.Usuario') -gt 0) {
        Write-Host 'Ya hay usuarios registrados; no se crea otro administrador.'
    } else {
        if (-not $Clave) { $Clave = Read-Host "Clave para el usuario '$Usuario' (mínimo 8 caracteres)" -AsSecureString }
        $plana = (New-Object Net.NetworkCredential '', $Clave).Password
        if ($plana.Length -lt 8) { throw 'La clave debe tener al menos 8 caracteres. Vuelva a ejecutar el instalador.' }
        [void](Invoke-Sql $cn @'
INSERT INTO dbo.Usuario (NOMBRE, USERS, CLAVE, POSICION, ACTIVO, SUCURSAL, ESTATUS, TURNO, CAJA)
VALUES (N'Administrador', @u, @c, N'ADM', 1, N'01', 1, 1, N'01');
'@ @{ '@u' = $Usuario; '@c' = $plana })
        Write-Host "Usuario '$Usuario' creado."
    }
} finally { $cn.Dispose() }

Write-Host "Listo. Base '$BaseDatos' instalada en '$Servidor'." -ForegroundColor Green
if ($Servidor -ne '.\SQLEXPRESS' -or $BaseDatos -ne 'DBPOSS') {
    Write-Host 'Recuerde ajustar la cadena de conexión en PS07C3\App.config.' -ForegroundColor Yellow
}
