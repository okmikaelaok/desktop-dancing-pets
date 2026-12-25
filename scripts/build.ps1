param([switch]$ForTests, [switch]$Portable)
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
  $compiler = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
  if ($ForTests -and $Portable) { throw 'Choose either a test build or a portable build.' }
  $output = if ($Portable) { 'artifacts/portable' } elseif ($ForTests) { 'artifacts/test-results' } else { 'bin' }
  $name = if ($Portable) { 'Desktop Dancing Pets.exe' } else { 'desktop-dancing-pets.exe' }
  New-Item -ItemType Directory -Force $output | Out-Null
  $sources = (Get-ChildItem -Path src, tests -Filter *.cs -File -Recurse).FullName
  & $compiler /nologo /target:winexe /optimize+ "/out:$output/$name" /reference:System.Drawing.dll /reference:System.Windows.Forms.dll @sources
  if ($LASTEXITCODE) { throw 'Build failed' }
  if ($Portable) {
    $exe = Get-Item -LiteralPath "$output/$name"
    $version = $exe.VersionInfo.ProductVersion
    $zip = "artifacts/Desktop-Dancing-Pets-v$version.zip"
    $files = @($exe.FullName, 'docs/README.txt', 'LICENSE', 'THIRD_PARTY_NOTICES.md')
    Compress-Archive -LiteralPath $files -DestinationPath $zip -Force
    Get-Item -LiteralPath $zip
  }
} finally {
  Pop-Location
}
