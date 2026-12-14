$ErrorActionPreference = 'Stop'
Add-Type -Path "$PSScriptRoot/../../Assets/_Project/Scripts/CauceRpg/WorldRules.cs"
$data = [System.Text.Json.JsonSerializer]::Deserialize[NeoCauce.WorldData]((Get-Content -Raw -LiteralPath "$PSScriptRoot/world.json"), [System.Text.Json.JsonSerializerOptions]@{IncludeFields=$true})
$tests = [System.Text.Json.JsonSerializer]::Deserialize[NeoCauce.WorldExamples]((Get-Content -Raw -LiteralPath "$PSScriptRoot/solutions.json"), [System.Text.Json.JsonSerializerOptions]@{IncludeFields=$true})
foreach($test in $tests.cases) {
    $region = $data.regions[$test.chapter]
    $map = $region.maps | Where-Object quest -eq $test.quest
    $state = [NeoCauce.WorldRules].GetMethod('New').Invoke($null,@($map.PSObject.BaseObject,$region.guide))
    foreach($action in $test.actions.ToCharArray()){
        $result=[NeoCauce.WorldRules]::Step($map,$state,[string]$action,$map.mode)
        if($result -ne 'ok'){throw "Paso rechazado en $($test.quest) ($action) $result"}
    }
    if(-not [NeoCauce.WorldRules]::Solved($map,$state)){throw "Sin resolver $($test.quest)"}
    if((ConvertTo-Json $state -Compress) -cne (ConvertTo-Json $test.state -Compress)){throw "Diferencia de estado en $($test.quest)"}
}
Write-Output "Paridad JS y C# verificada en $($tests.cases.Count) mapas."

