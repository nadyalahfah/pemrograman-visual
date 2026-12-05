$ErrorActionPreference = "Stop"

$Project = Join-Path $PSScriptRoot "..\Pertemuan-12-Menu-Dialog-MDI\Pertemuan-12-Menu-Dialog-MDI\Pertemuan-12-Menu-Dialog-MDI.vbproj"

$Output = Join-Path $PSScriptRoot "publish"

dotnet publish $Project `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:PublishTrimmed=false `
    -o $Output

if ($LASTEXITCODE -ne 0) {
    throw "Proses publish gagal."
}

Write-Host "Publish berhasil!" -ForegroundColor Green
Write-Host "Lokasi output: $Output"