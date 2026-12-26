$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$dotnet = (Get-Command dotnet.exe).Source
$sdk = Join-Path (Split-Path -Parent $dotnet) ('sdk\' + (& $dotnet --version))
$compiler = Join-Path $sdk 'Roslyn\bincore\csc.dll'
$target = Join-Path $root 'Temp\ModelTests'
New-Item -ItemType Directory -Force $target | Out-Null
$program = Join-Path $target 'Checks.exe'
$src = (Get-ChildItem "$root\Assets\_Game\Scripts\*.cs").FullName
$fx = "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319"
$refs = @("mscorlib","System","System.Core","System.Drawing","System.Web.Extensions","System.Xml","System.Runtime.Serialization") | ForEach-Object { "/r:$fx\$_.dll" }
& $dotnet $compiler /nologo /target:exe /optimize+ /langversion:9 /nostdlib $refs "/out:$program" $src "$PSScriptRoot\Checks.cs"
if ($LASTEXITCODE -ne 0) { throw 'Compilation failed' }
& $program
if ($LASTEXITCODE -ne 0) { throw 'Test failed' }
