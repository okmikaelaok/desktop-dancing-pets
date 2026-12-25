$ErrorActionPreference = 'Stop'
$repo = 'okmikaelaok/desktop-dancing-pets'
$release = gh api "repos/$repo/releases/latest" | ConvertFrom-Json
$name = 'Desktop-Dancing-Pets.zip'
$asset = $release.assets | Where-Object { $_.name -ceq $name -and $_.state -eq 'uploaded' }
if ($LASTEXITCODE -or $asset.digest -notmatch '^sha256:[a-f0-9]{64}$') { throw "Missing $name or SHA-256 digest" }
$url = "https://github.com/$repo/releases/latest/download/$name"
$site = 'https://desktopdancingpets.com/'
$file = New-TemporaryFile
try {
  foreach ($attempt in 1..12) {
    try {
      $query = "?verify=$([guid]::NewGuid())"
      $page = (Invoke-WebRequest "$site$query" -TimeoutSec 30).Content
      $badge = (Invoke-WebRequest "${site}release.svg$query" -TimeoutSec 30).Content
      if ($page -cnotmatch '(?s)<a\s+[^>]*id="download"[^>]*href="([^"]+)"' -or
          $Matches[1] -cne $url) { throw 'Unexpected website download URL' }
      if (!$badge.Contains("Stable release · $($release.tag_name)<")) { throw 'Stale badge' }
      Invoke-WebRequest $url -OutFile $file.FullName -TimeoutSec 30
      $digest = "sha256:$((Get-FileHash $file.FullName -Algorithm SHA256).Hash)"
      if ($digest -ne $asset.digest) { throw 'Website ZIP differs from the release' }
      Write-Output "Verified $($release.tag_name) $digest"
      return
    } catch {
      if ($attempt -eq 12) { throw }
      Write-Warning $_
      Start-Sleep 10
    }
  }
} finally {
  Remove-Item -LiteralPath $file.FullName
}
