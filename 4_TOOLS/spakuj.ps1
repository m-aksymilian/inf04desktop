# Packs ONE exam folder (desktopowa / konsolowa / testy) the way the sheets want it:
#   <folder>\<folder>.zip      whole project(s) + .sln, without bin / obj / .vs / TestResults
#   <folder>\*.cs              the source files you modified, copied OUT of the zip
#   <folder>\<Projekt>.exe     + .dll + .runtimeconfig.json ("plik uruchomieniowy", if it was built)
# Usage:
#   4_TOOLS\spakuj.bat C:\Users\...\Desktop\12345678901\desktopowa
#   4_TOOLS\spakuj.bat <folder> -Zip desktop.zip            (2023.06 wanted desktop.zip)
#   4_TOOLS\spakuj.bat <folder> -UsunProjekt                (afterwards delete the project folders)
# BEFORE packing: Build -> Build Solution in Visual Studio (so the .exe exists), close the running app.
param(
    [Parameter(Mandatory = $true)][string]$Folder,
    [string]$Zip = '',
    [switch]$UsunProjekt
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$Folder = (Get-Item $Folder).FullName
if ($Zip -eq '') { $Zip = (Split-Path $Folder -Leaf) + '.zip' }

# project folders = sub-folders that contain a .csproj
$projekty = @(Get-ChildItem $Folder -Directory | Where-Object { Get-ChildItem $_.FullName -Filter *.csproj -File })
if ($projekty.Count -eq 0) { throw "No project folder (with a .csproj) inside $Folder" }
$rozwiazania = @(Get-ChildItem $Folder -Filter *.sln -File)

# 1) stage + zip (.NET zip keeps hidden files such as .git; Compress-Archive in PS 5.1 does not)
$staging = Join-Path $env:TEMP ('spakuj_' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $staging | Out-Null
foreach ($p in $projekty) {
    robocopy $p.FullName (Join-Path $staging $p.Name) /E /XD bin obj .vs TestResults /NFL /NDL /NJH /NJS /NP | Out-Null
    if ($LASTEXITCODE -ge 8) { throw "robocopy failed ($LASTEXITCODE)" }
}
foreach ($s in $rozwiazania) { Copy-Item $s.FullName $staging }

# a project / solution that points to a project in ANOTHER exam folder (testy -> konsolowa):
# copy that project into the zip too and point the reference at the copy, so the zip builds on its own
$oryginaly = @{}                       # project folder name in the zip -> where it really is
foreach ($p in $projekty) { $oryginaly[$p.Name] = $p.FullName }
$doSprawdzenia = New-Object System.Collections.Queue
foreach ($plik in @(Get-ChildItem $staging -Recurse -File -Include *.csproj, *.sln)) { $doSprawdzenia.Enqueue($plik.FullName) }
while ($doSprawdzenia.Count -gt 0) {
    $plik = $doSprawdzenia.Dequeue()
    $tekst = [IO.File]::ReadAllText($plik)
    if ($plik.EndsWith('.sln')) {
        $bazaOryginalu = $Folder
        $wzorzec = '"(\.\.\\[^"]+\.csproj)"'
        $przedrostek = ''
    } else {
        $bazaOryginalu = $oryginaly[(Split-Path (Split-Path $plik -Parent) -Leaf)]
        $wzorzec = 'ProjectReference Include="([^"]+)"'
        $przedrostek = '..\'
    }
    $zmieniony = $tekst
    foreach ($m in [regex]::Matches($tekst, $wzorzec)) {
        $odwolanie = $m.Groups[1].Value
        $pelna = [IO.Path]::GetFullPath((Join-Path $bazaOryginalu $odwolanie))
        $katalog = Split-Path $pelna -Parent
        $nazwa = Split-Path $katalog -Leaf
        if (-not $oryginaly.ContainsKey($nazwa)) {
            # the project is outside this exam folder: copy it in and check its own references too
            robocopy $katalog (Join-Path $staging $nazwa) /E /XD bin obj .vs TestResults /NFL /NDL /NJH /NJS /NP | Out-Null
            if ($LASTEXITCODE -ge 8) { throw "robocopy failed ($LASTEXITCODE)" }
            $oryginaly[$nazwa] = $katalog
            $doSprawdzenia.Enqueue((Join-Path (Join-Path $staging $nazwa) (Split-Path $pelna -Leaf)))
        }
        $zmieniony = $zmieniony.Replace($odwolanie, $przedrostek + $nazwa + '\' + (Split-Path $pelna -Leaf))
    }
    if ($zmieniony -ne $tekst) { [IO.File]::WriteAllText($plik, $zmieniony, (New-Object Text.UTF8Encoding $true)) }
}
$oczekiwane = @(Get-ChildItem $staging -Recurse -File -Force).Count
$zipPath = Join-Path $Folder $Zip
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory($staging, $zipPath, [IO.Compression.CompressionLevel]::Optimal, $false)
Remove-Item -Recurse -Force $staging

$archiwum = [IO.Compression.ZipFile]::OpenRead($zipPath)
$wpisy = @($archiwum.Entries | Where-Object { $_.Name -ne '' })
$archiwum.Dispose()
$zipOk = $wpisy.Count -eq $oczekiwane -and @($wpisy | Where-Object { $_.Name -like '*.csproj' }).Count -ge 1
if ($zipOk) {
    Write-Host "Zip OK: $zipPath ($($wpisy.Count) files)" -ForegroundColor Green
} else {
    Write-Host "ZIP CHECK FAILED: $($wpisy.Count) of $oczekiwane files" -ForegroundColor Red
}

# 2) modified source files OUT of the zip (files identical to the clean template are skipped)
$szablonHashe = @{}
Get-ChildItem (Join-Path $repo '0_EXAM_TEMPLATE') -Recurse -File -Include *.cs | ForEach-Object { $szablonHashe[(Get-FileHash $_.FullName).Hash] = $true }
foreach ($p in $projekty) {
    $zrodla = Get-ChildItem $p.FullName -Recurse -File -Include *.cs, *.resx |
        Where-Object { $_.FullName -notmatch '\\(bin|obj|Properties)\\' }
    foreach ($plik in $zrodla) {
        if ($szablonHashe.ContainsKey((Get-FileHash $plik.FullName).Hash)) { continue }
        Copy-Item $plik.FullName (Join-Path $Folder $plik.Name) -Force
        Write-Host "  source copied out: $($p.Name)\$($plik.Name)"
    }
    # 3) executable (framework-dependent .exe needs its .dll and .runtimeconfig.json next to it)
    $exe = Get-ChildItem (Join-Path $p.FullName 'bin') -Recurse -Filter "$($p.Name).exe" -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($exe) {
        foreach ($ext in '.exe', '.dll', '.runtimeconfig.json') {
            $f = Join-Path $exe.DirectoryName ($p.Name + $ext)
            if (Test-Path $f) { Copy-Item $f $Folder -Force }
        }
        Write-Host "  executable copied out: $($p.Name).exe (+ .dll, .runtimeconfig.json)"
    } elseif (Get-ChildItem $p.FullName -Filter *.csproj | Select-String -Quiet 'IsTestProject') {
        # test project: no exe needed
    } else {
        Write-Host "  no .exe for $($p.Name) - Build the solution first if the sheet wants the executable" -ForegroundColor Yellow
    }
}

# 4) optional cleanup
if ($UsunProjekt) {
    if (-not $zipOk) { Write-Host 'Projects NOT deleted: the zip check failed.' -ForegroundColor Red; exit 1 }
    foreach ($p in $projekty) {
        try {
            Remove-Item -Recurse -Force $p.FullName -ErrorAction Stop
        } catch {
            Write-Host "Could not delete $($p.FullName) (file in use - close Visual Studio and the app). The zip is fine." -ForegroundColor Red
            exit 1
        }
    }
    foreach ($s in $rozwiazania) { Remove-Item $s.FullName -Force }
    Write-Host 'Project folders removed - only the zip, the sources and the exe remain.' -ForegroundColor Yellow
} else {
    Write-Host 'Projects kept. When everything is done (screenshots too) delete them or rerun with -UsunProjekt.'
}
