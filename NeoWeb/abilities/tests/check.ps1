$ErrorActionPreference = 'Stop'
Push-Location (Split-Path -Parent $PSScriptRoot)
try {
    node tests/growth.test.cjs
    if ($LASTEXITCODE) { throw 'Fallaron las pruebas web' }
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
    $runner = Join-Path $PSScriptRoot ('Parity-' + [Guid]::NewGuid() + '.exe')
    try {
        & $compiler /nologo /codepage:65001 /r:System.Web.Extensions.dll "/out:$runner" ..\..\Assets\_Project\Scripts\CauceRpg\Roster.cs ..\..\Assets\_Project\Scripts\CauceRpg\Growth.cs tests\Parity.cs
        if ($LASTEXITCODE) { throw 'Falló la compilación de C#' }
        & $runner
        if ($LASTEXITCODE) { throw 'Falló la prueba de paridad' }
    }
    finally {
        if (Test-Path -LiteralPath $runner) { Remove-Item -LiteralPath $runner }
    }
}
finally { Pop-Location }

