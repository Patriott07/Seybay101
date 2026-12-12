$p = [IO.File]::ReadAllText((Join-Path (Get-Location) 'Docs\tasks\generate_report.ps1'))
$p = $p -replace ([char]8221), ''
$p = $p -replace ([char]8220), ''
$p = $p -replace ([char]8224), '-'
$p = $p -replace ([char]226), '-'
Invoke-Expression $p
