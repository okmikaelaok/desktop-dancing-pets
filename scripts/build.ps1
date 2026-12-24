param([switch]$ForTests)
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
  $compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
  $output = if ($ForTests) { 'artifacts/test-results' } else { 'bin' }
  New-Item -ItemType Directory -Force $output | Out-Null
  $sources = (Get-ChildItem -Path src, tests -Filter *.cs -File -Recurse).FullName
  & $compiler /nologo /target:winexe /optimize+ "/out:$output/desktop-dancing-pets.exe" /reference:System.Drawing.dll /reference:System.Windows.Forms.dll @sources
  if ($LASTEXITCODE) { throw 'Build failed' }
} finally {
  Pop-Location
}
