# PowerShell 7. Compiles only the production C# sources; no Unity or external packages.
$ErrorActionPreference='Stop'
$Battle=Split-Path $PSScriptRoot
$Abilities=if($env:NEO_ABILITIES){$env:NEO_ABILITIES}else{Join-Path (Split-Path $Battle) 'abilities'}
$TempFile=New-TemporaryFile
try {
    node "$PSScriptRoot/battle.test.cjs" --traces $TempFile.FullName
    if($LASTEXITCODE -ne 0){throw "Falló la simulación JS"}
    $runtime = Join-Path $Battle '../../Assets/_Project/Scripts/CauceRpg'
    Add-Type -Path "$runtime/Roster.cs","$runtime/Growth.cs","$runtime/Combat.cs"
    $roster=[NeoCauce.Roster](Get-Content "$Abilities/units.json" -Raw | ConvertFrom-Json)
    $book=[NeoCauce.BossBook](Get-Content "$Battle/bosses.json" -Raw | ConvertFrom-Json)
    $traces=Get-Content $TempFile.FullName -Raw | ConvertFrom-Json
    $count=0
    foreach($trace in $traces){
        $engine=[NeoCauce.Combat]::new($roster,$book)
        $state=$engine.Start($trace.ch,[NeoCauce.Member[]]$trace.members)
        foreach($expected in $trace.states){
            $engine.Auto()
            $count++
            foreach($field in $expected.PSObject.Properties.Name){
                $left=ConvertTo-Json -InputObject $expected.$field -Depth 10 -Compress
                $right=ConvertTo-Json -InputObject $state.$field -Depth 10 -Compress
                if($field -eq 'units'){
                    # JSON field order differs between JS records and .NET public fields.
                    for($i=0;$i -lt $state.units.Length;$i++){
                        foreach($key in $expected.units[$i].PSObject.Properties.Name){
                            if(($state.units[$i].$key -join ',') -cne ($expected.units[$i].$key -join ',')){
                                throw "Turno $count, unidad $i, campo $key"
                            }
                        }
                    }
                } elseif($left -cne $right){
                    throw "Turno $count, campo $field, JS $left, C# $right"
                }
            }
        }
    }
    Write-Output "Paridad C# y JS verificada en $count turnos."
} finally {
    Remove-Item -LiteralPath $TempFile.FullName
}
