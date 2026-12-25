param([pscustomobject]$Release)
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
  $output = 'artifacts/pages'
  New-Item -ItemType Directory -Force "$output/privacy" | Out-Null
  Copy-Item -Path 'site/*' -Destination $output -Recurse -Force
  $label = 'View releases'
  if ($Release) {
    $tag = $Release.tag_name
    if ($Release.draft -or $Release.prerelease -or $tag -cnotmatch '^v[0-9]+\.[0-9]+\.[0-9]+$') {
      throw 'Expected a published stable vX.Y.Z release'
    }
    $label = "Stable release · $tag"
    $base = 'https://github.com/okmikaelaok/desktop-dancing-pets/releases'
    $zip = "Desktop-Dancing-Pets-$tag.zip"
    $url = "$base/download/$tag/$zip"
    $asset = $Release.assets | Where-Object {
      $_.state -eq 'uploaded' -and $_.name -ceq $zip -and $_.browser_download_url -ceq $url
    }
    if ($asset) {
      $page = Get-Content "$output/index.html" -Raw
      $page = $page.Replace("$base/latest", $url).Replace('Download ZIP</a>', "Download ZIP ($tag)</a>")
      Set-Content "$output/index.html" $page -NoNewline
    } else {
      Write-Warning "Missing $zip. Linking to the GitHub release page instead."
    }
  }
  @"
<svg xmlns="http://www.w3.org/2000/svg" width="246" height="32" role="img" aria-label="$label">
  <rect x="1" y="1" width="244" height="30" rx="15" fill="#8af1de" stroke="#191638" stroke-width="2"/>
  <text x="123" y="21" text-anchor="middle" fill="#191638" font-family="Arial,sans-serif" font-size="15" font-weight="bold">$label</text>
</svg>
"@ | Set-Content "$output/release.svg" -Encoding utf8
  $policy = (ConvertFrom-Markdown -Path 'PRIVACY.md').Html
  @"
<!doctype html>
<html lang="en">
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Privacy Policy | Desktop Dancing Pets</title>
<link rel="icon" type="image/svg+xml" href="../rammy-icon.svg">
<style>
body { margin: 0; background: #008584; color: #14142a; font: 16px/1.6 Consolas, monospace }
main { max-width: 76ch; margin: 4vh auto; background: silver; border: 3px outset white; padding: 4px; box-shadow: 5px 5px #003d4480 }
header, nav { font: bold 15px Tahoma, sans-serif; padding: 8px }
header { background: linear-gradient(95deg, navy, #1084d0); color: white }
article { background: white; border: 3px inset silver; padding: clamp(12px,4vw,36px); overflow-wrap: anywhere }
h1 { margin-top: 0; font-size: 1.45em }
h2 { font-size: 1.15em; margin-top: 1.6em }
li { margin-bottom: 12px }
ul { padding-left: 1.3em }
a { color: navy }
</style>
<main>
<header>Privacy.txt - Notepad</header>
<nav><a href="../">← Back to the demo</a></nav>
<article>$policy</article>
</main>
</html>
"@ | Set-Content "$output/privacy/index.html" -Encoding utf8
} finally {
  Pop-Location
}
