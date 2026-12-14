# PowerShell 7. Cada suite C# compila un conjunto independiente de tipos.
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    foreach ($suite in 'visuals.cjs','story/story.test.cjs','creatures/check.cjs','journey.test.cjs') {
        node $suite --check
        if ($LASTEXITCODE) { throw $suite }
    }
    foreach ($suite in 'abilities/tests/check.ps1','battle/Tests/parity.ps1','world/verify.ps1','check-port.ps1') {
        pwsh -NoProfile -File $suite
        if ($LASTEXITCODE) { throw $suite }
    }
} finally { Pop-Location }
