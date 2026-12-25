$ErrorActionPreference = 'Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
  $output = 'artifacts/pages'
  New-Item -ItemType Directory -Force "$output/privacy" | Out-Null
  Copy-Item -Path 'site/*' -Destination $output -Recurse -Force
  $policy = (ConvertFrom-Markdown -Path 'PRIVACY.md').Html
  @"
<!doctype html>
<html lang="en">
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Privacy Policy | Desktop Dancing Pets</title>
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
<nav><a href="../index.html">← Back to the demo</a></nav>
<article>$policy</article>
</main>
</html>
"@ | Set-Content "$output/privacy/index.html" -Encoding utf8
} finally {
  Pop-Location
}
