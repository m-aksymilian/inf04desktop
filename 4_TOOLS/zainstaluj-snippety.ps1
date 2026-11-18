# Installs the block snippets into Visual Studio (2022 / 2019): copies 4_TOOLS\snippets\visual-studio\*.snippet
# to Documents\Visual Studio <ver>\Code Snippets\Visual C#\My Code Snippets\INF04
# Then in the code editor type the shortcut (ctrl05, evt02, str01 ...) and press Tab twice.
# Visual Studio picks them up on the next start (or Tools -> Code Snippets Manager -> refresh).
$ErrorActionPreference = 'Stop'
$zrodlo = Join-Path $PSScriptRoot 'snippets\visual-studio'
$dokumenty = [Environment]::GetFolderPath('MyDocuments')
$zainstalowano = 0
foreach ($wersja in '2022', '2019') {
    $vs = Join-Path $dokumenty "Visual Studio $wersja"
    if (-not (Test-Path $vs)) { continue }
    $cel = Join-Path $vs 'Code Snippets\Visual C#\My Code Snippets\INF04'
    New-Item -ItemType Directory -Force $cel | Out-Null
    Copy-Item (Join-Path $zrodlo '*.snippet') $cel -Force
    $ile = @(Get-ChildItem $cel -Filter *.snippet).Count
    Write-Host "Visual Studio $($wersja): $ile snippets -> $cel" -ForegroundColor Green
    $zainstalowano++
}
if ($zainstalowano -eq 0) {
    Write-Host 'No Documents\Visual Studio 20xx folder - start Visual Studio once, or import by hand:' -ForegroundColor Yellow
    Write-Host "  Tools -> Code Snippets Manager -> Language: CSharp -> Add... -> $zrodlo"
}
