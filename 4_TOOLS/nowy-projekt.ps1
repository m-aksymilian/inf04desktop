# Creates the exam folders with ready-to-open Visual Studio projects (works OFFLINE).
#   4_TOOLS\nowy-projekt.bat 12345678901
#   4_TOOLS\nowy-projekt.bat 12345678901 -Desktop desktop -Konsola konsola -Testy -Cel D:\
# Default names = 2024/2025 sheets. CHECK THE SHEET and pass the folder names it uses.
# Result:
#   <Cel>\<numer>\desktopowa\Desktopowa.sln + Desktopowa\   (WinForms, title already has your number)
#   <Cel>\<numer>\konsolowa\Konsola.sln     + Konsola\      (console, doc header with your number)
#   <Cel>\<numer>\testy\Testy\                               (only with -Testy; MSTest, offline packages)
#   <Cel>\<numer>\dokumentacja\egzamin.txt
param(
    [Parameter(Mandatory = $true)][string]$Numer,
    [string]$Desktop = 'desktopowa',
    [string]$Konsola = 'konsolowa',
    [string]$Dokumentacja = 'dokumentacja',
    [switch]$Testy,
    [string]$FolderTestow = 'testy',
    [string]$Cel = [Environment]::GetFolderPath('Desktop')
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$szablon = Join-Path $repo '3_EXAM_TEMPLATE'
$baza = Join-Path $Cel $Numer

# .NET version installed on THIS computer (the template says net9.0; the exam PC may have 8.0)
$wersja = $null
try {
    $sdk = (& dotnet --version) 2>$null
    if ($sdk -match '^(\d+)\.') { $wersja = "net$($Matches[1]).0" }
} catch { }

function Kopiuj-Projekt([string]$nazwa, [string]$doFolderu) {
    $cel = Join-Path $doFolderu $nazwa
    if (Test-Path $cel) { throw "$cel already exists - nothing changed" }
    Copy-Item -Recurse (Join-Path $szablon $nazwa) $cel
    Get-ChildItem $cel -Recurse -Include bin, obj, TestResults -Directory | Remove-Item -Recurse -Force
    foreach ($plik in Get-ChildItem $cel -Recurse -File -Include *.cs, *.csproj) {
        $tekst = [IO.File]::ReadAllText($plik.FullName)
        $nowy = $tekst.Replace('00000000000', $Numer)
        if ($wersja) { $nowy = $nowy -replace 'net\d+\.0', $wersja }
        if ($nowy -ne $tekst) { [IO.File]::WriteAllText($plik.FullName, $nowy, (New-Object Text.UTF8Encoding $true)) }
    }
    return $cel
}

function Nowe-Rozwiazanie([string]$folder, [string]$nazwa, [string[]]$projekty) {
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { return }
    Push-Location $folder
    try {
        & dotnet new sln -n $nazwa --force | Out-Null
        foreach ($p in $projekty) { & dotnet sln "$nazwa.sln" add $p | Out-Null }
    } finally { Pop-Location }
}

foreach ($f in @($Desktop, $Konsola, $Dokumentacja)) {
    New-Item -ItemType Directory -Force (Join-Path $baza $f) | Out-Null
}

$folderDesktop = Join-Path $baza $Desktop
$folderKonsola = Join-Path $baza $Konsola
Kopiuj-Projekt 'Desktopowa' $folderDesktop | Out-Null
Kopiuj-Projekt 'Konsola' $folderKonsola | Out-Null
Nowe-Rozwiazanie $folderDesktop 'Desktopowa' @('Desktopowa\Desktopowa.csproj')

if ($Testy) {
    $folderTesty = Join-Path $baza $FolderTestow
    New-Item -ItemType Directory -Force $folderTesty | Out-Null
    $projektTestow = Kopiuj-Projekt 'Testy' $folderTesty
    # the test project references the console project in the other folder
    $csproj = Join-Path $projektTestow 'Testy.csproj'
    $tekst = [IO.File]::ReadAllText($csproj).Replace('..\Konsola\Konsola.csproj', "..\..\$Konsola\Konsola\Konsola.csproj")
    [IO.File]::WriteAllText($csproj, $tekst, (New-Object Text.UTF8Encoding $true))
    Nowe-Rozwiazanie $folderKonsola 'Konsola' @('Konsola\Konsola.csproj', "..\$FolderTestow\Testy\Testy.csproj")
} else {
    Nowe-Rozwiazanie $folderKonsola 'Konsola' @('Konsola\Konsola.csproj')
}

$doc = Join-Path (Join-Path $baza $Dokumentacja) 'egzamin.txt'
if (-not (Test-Path $doc)) {
    @(
        'System operacyjny: Windows 11',
        'Środowiska programistyczne: Microsoft Visual Studio 2022',
        'Języki programowania: C#',
        'Biblioteki / frameworki: .NET, Windows Forms' + $(if ($Testy) { ', MSTest' } else { '' })
    ) | Set-Content $doc -Encoding utf8
}

Write-Host ''
Write-Host "Ready: $baza   (.NET: $(if ($wersja) { $wersja } else { 'dotnet not found - template version kept' }))" -ForegroundColor Green
Write-Host "  desktop: open $folderDesktop\Desktopowa.sln"
Write-Host "  console: open $folderKonsola\Konsola.sln$(if ($Testy) { ' (contains the test project too)' })"
Write-Host '  2025.06 put "egzamin" in the MAIN folder - move the file if the sheet says so.'
