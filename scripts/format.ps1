param([switch]$Check)
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
  $version = '1.4.3'
  $directory = ".tools/csharpier-$version"
  $tool = "$directory/tools/net10.0/any/CSharpier.dll"
  if (!(Test-Path $tool)) {
    New-Item -ItemType Directory -Force .tools | Out-Null
    $package = ".tools/csharpier-$version.zip"
    Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/csharpier/$version/csharpier.$version.nupkg" -OutFile $package
    if ((Get-FileHash $package).Hash -ne '262EE89457C0BB9E8C7C0B128E2C546CAA0310B2A7CDCC19CB3FE98FE23A5CEC') {
      throw 'Unexpected CSharpier package hash'
    }
    Expand-Archive $package $directory -Force
  }
  $operation = if ($Check) { 'check' } else { 'format' }
  $files = (Get-ChildItem -Path src, tests -Filter *.cs -File -Recurse).FullName
  dotnet $tool $operation @files
  if ($LASTEXITCODE) { throw 'CSharpier failed' }
} finally {
  Pop-Location
}
