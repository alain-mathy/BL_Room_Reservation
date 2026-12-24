$templatePath = $PSScriptRoot

Write-Host "1. Nettoyage des dossiers bin, obj et .vs..." -ForegroundColor Cyan
Get-ChildItem -Path $templatePath -Include bin, obj, .vs -Recurse -Force -Directory | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue

Write-Host "2. Installation / Mise a jour du template .NET..." -ForegroundColor Cyan
dotnet new install $templatePath --force

Write-Host "Termine ! Le template est pret dans Visual Studio." -ForegroundColor Green
Pause
