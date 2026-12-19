# Yeni sürüm yayınlar: iki programı derler, SHA256SUMS.txt üretir ve GitHub Release oluşturur.
# Önce Directory.Build.props içindeki <Version> değerini artır.
#   .\release.ps1 -Notes "Neler değişti"
#   .\release.ps1 -Notes "..." -DryRun    (yalnızca dist klasörünü hazırlar, yayınlamaz)
param(
    [Parameter(Mandatory = $true)][string]$Notes,
    [switch]$DryRun
)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$version = ([xml](Get-Content "$root\Directory.Build.props")).Project.PropertyGroup.Version
if (-not $version) { throw "Directory.Build.props içinde Version bulunamadı." }
$tag = "v$version"

$dist = Join-Path $root 'dist'
if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }
New-Item -ItemType Directory $dist | Out-Null

foreach ($p in 'IKYGCoopTest', 'IKYGCoopPanel') {
    dotnet build "$root\src\$p\$p.csproj" -c Release --nologo -v q
    if ($LASTEXITCODE -ne 0) { throw "$p derlenemedi." }
    Copy-Item "$root\src\$p\bin\Release\net48\$p.exe" $dist
}

$sums = Get-ChildItem $dist -Filter *.exe | Sort-Object Name | ForEach-Object {
    "{0}  {1}" -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLower(), $_.Name
}
[IO.File]::WriteAllLines("$dist\SHA256SUMS.txt", $sums)
$sums

if ($DryRun) { Write-Host "DryRun: $tag yayınlanmadı, dosyalar $dist içinde."; return }

gh release create $tag "$dist\IKYGCoopTest.exe" "$dist\IKYGCoopPanel.exe" "$dist\SHA256SUMS.txt" --title "$tag" --notes $Notes
if ($LASTEXITCODE -ne 0) { throw "GitHub Release oluşturulamadı." }
Write-Host "$tag yayınlandı."
