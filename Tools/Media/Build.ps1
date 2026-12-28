$ErrorActionPreference='Stop'
$framework="$env:WINDIR/Microsoft.NET/Framework64/v4.0.30319"
$sdk="${env:ProgramFiles(x86)}/Windows Kits/10/UnionMetadata/10.0.26100.0/Windows.winmd"
$out=Join-Path $PSScriptRoot '..\..\Assets\StreamingAssets\PetMedia.exe'
& "$framework/csc.exe" /nologo /target:exe "/out:$out" "/reference:$sdk" "/reference:$framework\System.Runtime.WindowsRuntime.dll" "/reference:${env:ProgramFiles(x86)}/Reference Assemblies/Microsoft/Framework/.NETFramework/v4.7.1/Facades/System.Runtime.dll" "$PSScriptRoot\PetMedia.cs" "$PSScriptRoot\BassMeter.cs"
if($LASTEXITCODE){throw "PetMedia build failed"}
