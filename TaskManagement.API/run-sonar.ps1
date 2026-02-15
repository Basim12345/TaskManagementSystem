# Run SonarQube analysis for C# backend
# Prerequisites: SonarQube server running (e.g. http://localhost:9000), dotnet-sonarscanner installed
# Install scanner: dotnet tool install --global dotnet-sonarscanner

param(
    [string]$SonarHostUrl = "http://localhost:9000",
    [string]$ProjectKey = "taskmanagement-api",
    [string]$ProjectName = "TaskManagement.API"
)

$ErrorActionPreference = "Stop"
$apiDir = $PSScriptRoot

Push-Location $apiDir

try {
    Write-Host "=== SonarQube analysis (C#) - Begin ===" -ForegroundColor Cyan
    dotnet sonarscanner begin `
        /k:$ProjectKey `
        /n:$ProjectName `
        /d:sonar.host.url=$SonarHostUrl `
        /d:sonar.exclusions="**/bin/**/*,**/obj/**/*,**/logs/**/*,**/.vs/**/*,**/Migrations/**/*"

    Write-Host "=== Build ===" -ForegroundColor Cyan
    dotnet build --no-incremental

    Write-Host "=== SonarQube analysis - End ===" -ForegroundColor Cyan
    dotnet sonarscanner end /d:sonar.host.url=$SonarHostUrl

    Write-Host "Done. Open $SonarHostUrl to view results." -ForegroundColor Green
}
finally {
    Pop-Location
}
