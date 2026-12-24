$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
& "$PSScriptRoot/build.ps1" -ForTests
$results = Join-Path $root 'artifacts/test-results'
$process = Start-Process -FilePath "$results/desktop-dancing-pets.exe" -ArgumentList /test -WorkingDirectory $results -WindowStyle Hidden -Wait -PassThru
if ($process.ExitCode -ne 0) { throw "Desktop Dancing Pets tests failed with exit code $($process.ExitCode)" }
Get-Content -LiteralPath "$results/test.txt"
