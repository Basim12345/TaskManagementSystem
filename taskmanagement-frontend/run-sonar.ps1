# Run SonarQube analysis for JavaScript/React frontend
# Prerequisites: SonarQube server at http://localhost:9000, npm install done (@sonar/scan in devDependencies)

param(
    [string]$SonarHostUrl = "http://localhost:9000"
)

$ErrorActionPreference = "Stop"
$frontendDir = $PSScriptRoot

Push-Location $frontendDir

try {
    $env:SONAR_HOST_URL = $SonarHostUrl
    Write-Host "=== SonarQube analysis (JavaScript/React) ===" -ForegroundColor Cyan
    npm run sonar -- -Dsonar.host.url=$SonarHostUrl
    Write-Host "Done. Open $SonarHostUrl to view results." -ForegroundColor Green
}
finally {
    Pop-Location
}
