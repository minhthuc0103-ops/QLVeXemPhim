param(
    [string]$MariaDbBin = 'C:\Program Files\MariaDB 11.8\bin',
    [string]$Server = '127.0.0.1',
    [int]$Port = 3307,
    [string]$User = 'root',
    [string]$OutDir = ''
)

$ErrorActionPreference = 'Stop'
$dump = Join-Path $MariaDbBin 'mariadb-dump.exe'
if (-not (Test-Path -LiteralPath $dump -PathType Leaf)) {
    throw "Not found: $dump. Supply -MariaDbBin with your installation directory."
}
if ($OutDir -eq '') {
    $repo = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
    $OutDir = Join-Path $repo 'backup'
}
New-Item -ItemType Directory -Path $OutDir -Force | Out-Null
$file = Join-Path (Resolve-Path -LiteralPath $OutDir).Path (
    'QLVeXemPhim_{0}.sql' -f (Get-Date -Format 'yyyyMMdd_HHmmss_fff')
)
$arguments = @(
    "--host=$Server", "--port=$Port", "--user=$User", '--password',
    '--default-character-set=utf8mb4', '--single-transaction',
    '--routines', '--triggers', '--events', '--databases', 'QLVeXemPhim',
    "--result-file=$file"
)
& $dump @arguments
if ($LASTEXITCODE -ne 0) { throw 'Backup failed. Review the client error above.' }
if ((Get-Item -LiteralPath $file).Length -eq 0) { throw 'Backup file is empty.' }
Write-Host 'Backup completed. Keep this file for the restore demo:'
Write-Output $file
