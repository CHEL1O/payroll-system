param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$source = Join-Path $root "src\PayrollSystem"
$testSource = Join-Path $PSScriptRoot "PayrollSystem.Tests"
$output = Join-Path $PSScriptRoot "bin\$Configuration"

$framework = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
if (-not (Test-Path $framework)) {
    $framework = "C:\Windows\Microsoft.NET\Framework\v4.0.30319"
}

$csc = Join-Path $framework "csc.exe"
if (-not (Test-Path $csc)) {
    throw "Не найден компилятор C#: $csc"
}

New-Item -ItemType Directory -Force -Path $output | Out-Null

$references = @(
    "/r:System.dll",
    "/r:System.Core.dll",
    "/r:System.Data.dll",
    "/r:System.Drawing.dll",
    "/r:System.Windows.Forms.dll",
    "/r:System.Xml.dll",
    "/r:System.Configuration.dll"
)

Write-Host "Сборка приложения..."
$appExe = Join-Path $output "PayrollSystem.exe"
$appManifest = Join-Path $source "app.manifest"
$appSources = @(Get-ChildItem (Join-Path $source "*.cs") | Select-Object -ExpandProperty FullName)
$appSources += @(Get-ChildItem (Join-Path $source "Forms\*.cs") | Select-Object -ExpandProperty FullName)
& $csc /nologo /codepage:65001 /target:winexe "/out:$appExe" "/win32manifest:$appManifest" $references $appSources
if ($LASTEXITCODE -ne 0) {
    throw "Сборка приложения завершилась с ошибкой."
}
Copy-Item (Join-Path $source "App.config") (Join-Path $output "PayrollSystem.exe.config") -Force

Write-Host "Сборка тестов..."
$testExe = Join-Path $output "PayrollSystem.Tests.exe"
$testSources = @(Get-ChildItem (Join-Path $testSource "*.cs") | Select-Object -ExpandProperty FullName)
& $csc /nologo /codepage:65001 /target:exe "/out:$testExe" "/r:$appExe" $references $testSources
if ($LASTEXITCODE -ne 0) {
    throw "Сборка тестов завершилась с ошибкой."
}
Copy-Item (Join-Path $testSource "App.config") (Join-Path $output "PayrollSystem.Tests.exe.config") -Force

Write-Host "Запуск тестов..."
& $testExe
exit $LASTEXITCODE
