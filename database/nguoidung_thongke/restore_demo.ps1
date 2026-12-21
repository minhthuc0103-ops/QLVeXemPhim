param(
    [Parameter(Mandatory = $true)][string]$BackupFile,
    [string]$DatabaseTest = 'QLVeXemPhim_RestoreTest',
    [string]$MariaDbBin = 'C:\Program Files\MariaDB 11.8\bin',
    [string]$Server = '127.0.0.1',
    [int]$Port = 3307,
    [string]$User = 'root'
)

$ErrorActionPreference = 'Stop'
# Only allow a dedicated demo database. Never accept the application database.
if ($DatabaseTest -notmatch '^QLVeXemPhim_(RestoreTest|Demo)(_[A-Za-z0-9_]+)?$' -or $DatabaseTest.Length -gt 64) {
    throw 'DatabaseTest must be QLVeXemPhim_RestoreTest or QLVeXemPhim_Demo with an optional suffix.'
}
$client = Join-Path $MariaDbBin 'mariadb.exe'
if (-not (Test-Path -LiteralPath $client -PathType Leaf)) { throw "Not found: $client" }
$source = (Resolve-Path -LiteralPath $BackupFile).Path
$sql = [System.IO.File]::ReadAllText($source, [System.Text.Encoding]::UTF8)
if ([regex]::Matches($sql, '(?im)^CREATE DATABASE[^\r\n]*`QLVeXemPhim`').Count -ne 1) {
    throw 'Expected a single-database QLVeXemPhim dump created by backup.ps1.'
}
if ($sql -match '(?im)^DROP DATABASE') { throw 'This demo does not accept DROP DATABASE statements.' }
$targetQuoted = '`' + $DatabaseTest + '`'
$sql = [regex]::Replace($sql, '(?i)`QLVeXemPhim`', $targetQuoted)
$sql = [regex]::Replace($sql, '(?im)^CREATE DATABASE[^\r\n]*;',
    "CREATE DATABASE IF NOT EXISTS $targetQuoted CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;")
$uses = [regex]::Matches($sql, '(?im)^USE[^\r\n]*;')
if ($uses.Count -eq 0) { throw 'No USE statement was found.' }
foreach ($use in $uses) {
    if ($use.Value.Trim() -cne "USE $targetQuoted;") {
        throw 'Unexpected database selection found. Import was cancelled.'
    }
}
if ($sql -match '(?i)`QLVeXemPhim`') { throw 'The original database is still referenced.' }
$demoFile = Join-Path (Split-Path $source -Parent) (
    '{0}_{1}.sql' -f $DatabaseTest, (Get-Date -Format 'yyyyMMdd_HHmmss_fff')
)
[System.IO.File]::WriteAllText($demoFile, $sql, [System.Text.UTF8Encoding]::new($false))
$forwardPath = $demoFile.Replace('\', '/')
$arguments = @(
    '--no-defaults', "--host=$Server", "--port=$Port", "--user=$User", '--password',
    '--default-character-set=utf8mb4', '--abort-source-on-error',
    "--execute=source $forwardPath"
)
Write-Host "Restoring the complete dump into $DatabaseTest. Its tables will be recreated."
& $client @arguments
if ($LASTEXITCODE -ne 0) { throw 'Restore failed. Review the client error above.' }
Write-Host "Restore completed: $DatabaseTest"
