# Windows PowerShell 5.1, SQL Server 2016+ (compatibility level 130+).
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string] $Database,
    [string] $Server = '.\SQLEXPRESS',
    [switch] $Apply
)
$ErrorActionPreference = 'Stop'
$settings = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$settings['Data Source'] = $Server
$settings['Initial Catalog'] = $Database
$settings['Integrated Security'] = $true
$settings['Connect Timeout'] = 30
$connection = New-Object System.Data.SqlClient.SqlConnection($settings.ConnectionString)
try {
    $connection.Open()
    $command = $connection.CreateCommand()
    $command.CommandTimeout = 150
    $command.CommandText = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'NhapMauToanQuoc.sql') -Raw -Encoding UTF8
    $command.Parameters.Add('@catalog', [System.Data.SqlDbType]::NVarChar, -1).Value = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'DanhMucToanQuoc.json') -Raw -Encoding UTF8
    $command.Parameters.Add('@apply', [System.Data.SqlDbType]::Bit).Value = $Apply.IsPresent
    $table = New-Object System.Data.DataTable
    $table.Load($command.ExecuteReader())
    $table | Format-Table -AutoSize
}
finally {
    $connection.Dispose()
}
