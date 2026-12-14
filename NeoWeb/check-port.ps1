# PowerShell 7. Verificación sin dependencias del editor ni de la interfaz.
$ErrorActionPreference = 'Stop'
$runtime = Join-Path $PSScriptRoot '../Assets/_Project/Scripts/CauceRpg'
Add-Type -Path (Get-ChildItem $runtime -Recurse -Filter *.cs | Select-Object -ExpandProperty FullName)
$options = [System.Text.Json.JsonSerializerOptions]::new()
$options.IncludeFields = $true
function Read-CauceJson([string]$file, [Type]$type) {
    $content = [IO.File]::ReadAllText((Join-Path $PSScriptRoot $file))
    return [System.Text.Json.JsonSerializer]::Deserialize($content,$type,$options)
}
function Assert-CauceValue($actual,$expected,[string]$label) {
    if (($actual | ConvertTo-Json -Compress -Depth 32) -cne ($expected | ConvertTo-Json -Compress -Depth 32)) {
        throw "$label · $actual / $expected"
    }
}
$book = Read-CauceJson 'story/campaign.json' ([NeoCauce.CampaignBook])
$routes = node (Join-Path $PSScriptRoot 'story/parity.cjs') | ConvertFrom-Json
if ($LASTEXITCODE -ne 0 -or $routes.Count -ne 4) { throw 'Faltan rutas de referencia' }
foreach ($route in $routes) {
    $engine = [NeoCauce.Campaign]::new($book,$null)
    $chapter = 0
    foreach ($step in $route.steps) {
        $engine.See($step.id)
        $lines = $engine.Lines($step.id)
        Assert-CauceValue $lines.Length $step.lines.Count $step.id
        for ($j=0; $j -lt $lines.Length; $j++) {
            $line=$lines[$j]
            Assert-CauceValue @($line.who,$line.text,$line.face) $step.lines[$j] $step.id
        }
        Assert-CauceValue ($engine.Choose($step.id,$step.index)) $step.result $step.id
        if ($engine.Ready($chapter)) {
            Assert-CauceValue ($engine.Close($chapter)) $route.exits[$chapter] "Capítulo $chapter"
            $chapter++
        }
    }
    Assert-CauceValue ($engine.Winner()) $route.ending.id 'Desenlace'
    Assert-CauceValue ($engine.Epilogue()) $route.ending.epilogue 'Epílogo'
    Assert-CauceValue $engine.State.votes $route.votes 'Votos'
}
Write-Output 'C# y navegador · 4 rutas, 384 decisiones, diálogos y epílogos coincidentes'

$units = Read-CauceJson 'abilities/units.json' ([NeoCauce.Roster])
$reference = node (Join-Path $PSScriptRoot 'journey.test.cjs') --save
if ($LASTEXITCODE) { throw 'Falló la travesía web' }
$export = [System.Text.Json.JsonSerializer]::Deserialize($reference,[NeoCauce.JourneySave],$options)
$journey = [NeoCauce.Journey]::new($book,$units,$null)
foreach ($decision in $export.story.done) {
    $id = $decision.id
    if ($journey.Open($id)) { throw "Faltó la puerta de $id" }
    if (!$journey.Solve($id) -or $journey.Solve($id)) { throw "Premio duplicado $id" }
    if (!$journey.Open($id) -or !$journey.Choose($decision.choice)) { throw "Escena $id" }
    if ($journey.story.Ready($journey.save.chapter)) {
        if ($journey.save.chapter -in 6,8) {
            $ids = if ($journey.save.chapter -eq 6) { 6,40,44 } else { 148,149,150 }
            for ($slot=0; $slot -lt 3; $slot++) {
                if (!$journey.Swap($slot,$ids[$slot])) {throw "Relevo $slot"}
            }
        }
        if ($journey.Close() -or !$journey.Win() -or $journey.Win() -or !$journey.Close()) { throw "Guardián $id" }
        $journey.Continue()
        $snapshot = [System.Text.Json.JsonSerializer]::Serialize($journey.save,$options)
        $journey = [NeoCauce.Journey]::new($book,$units,[System.Text.Json.JsonSerializer]::Deserialize($snapshot,[NeoCauce.JourneySave],$options))
    }
}
foreach ($field in 'stage','chapter','drops','log','party','story') {
    Assert-CauceValue $journey.save.$field $export.$field "Partida / $field"
}
$loaded = [NeoCauce.Journey]::new($book,$units,$export)
Assert-CauceValue ($loaded.story.Epilogue()) ($journey.story.Epilogue()) 'Continuidad del epílogo'
$camp = [NeoCauce.Journey]::new($book,$units,$null)
$camp.save.drops = 5
if (!$camp.Train(0) -or !$camp.Evolve(0) -or !$camp.Swap(0,1) -or !$camp.Swap(0,6)) { throw 'Equipo' }
Write-Output 'Partida web en C# · 27 misiones principales, 9 controles de victoria, 9 recargas, equipo y epílogo'
