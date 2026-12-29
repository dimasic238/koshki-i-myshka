param([switch]$Test)
$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
$game = Join-Path (Split-Path -Parent $PSScriptRoot) 'cats and rat.exe'
$temporary = Join-Path ([IO.Path]::GetTempPath()) ('CatsAndRat-' + [Guid]::NewGuid().ToString('N'))
$maker = Join-Path $temporary 'IconMaker.exe'
$icon = Join-Path $temporary 'cat.ico'
$rules = Join-Path $temporary 'RulesTests.exe'
$ui = Join-Path $temporary 'InterfaceTests.exe'
function Invoke-GameCompiler {
    & $compiler /nologo /codepage:65001 /platform:anycpu /optimize+ /warn:4 /warnaserror+ /r:System.Drawing.dll /r:System.Windows.Forms.dll @args
    if ($LASTEXITCODE -ne 0) { throw 'C# build failed' }
}
Push-Location $PSScriptRoot
try {
    New-Item -Path $temporary -ItemType Directory | Out-Null
    Invoke-GameCompiler /target:exe "/out:$maker" Art.cs tools\IconMaker.cs
    & $maker $icon
    if ($LASTEXITCODE -ne 0) { throw 'Icon generation failed' }
    if ($Test) {
        Invoke-GameCompiler /target:exe "/out:$rules" Game.cs Computer.cs tests\RulesTests.cs
        & $rules
        if ($LASTEXITCODE -ne 0) { throw 'Rules tests failed' }
        Invoke-GameCompiler /target:exe "/out:$ui" "/win32icon:$icon" /main:CatsAndRat.InterfaceTests *.cs tests\InterfaceTests.cs
        & $ui
        if ($LASTEXITCODE -ne 0) { throw 'Interface tests failed' }
    }
    Invoke-GameCompiler /target:winexe "/out:$game" "/win32icon:$icon" /win32manifest:app.manifest *.cs
    Write-Output "Built $game"
}
finally {
    Pop-Location
    foreach ($file in @($maker,$icon,$rules,$ui)) {
        if (Test-Path -LiteralPath $file) { Remove-Item -LiteralPath $file -Force }
    }
    if (Test-Path -LiteralPath $temporary) { Remove-Item -LiteralPath $temporary }
}
