$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$web = Join-Path $root 'src/StudentTeacher.Web'
$target = Join-Path $root 'src/StudentTeacher.API/wwwroot'
Push-Location -LiteralPath $web
try {
    $env:VITE_API_URL = '/api'
    npm.cmd run build
    if ($LASTEXITCODE -ne 0) { throw 'React build failed.' }
    New-Item -ItemType Directory -Force -Path $target | Out-Null
    Copy-Item -Path (Join-Path $web 'dist/*') -Destination $target -Recurse -Force
} finally {
    Pop-Location
}