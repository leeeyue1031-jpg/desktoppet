$out=Join-Path $PSScriptRoot '..\..\Assets\StreamingAssets\PetTray.exe'
& "$env:WINDIR/Microsoft.NET/Framework64/v4.0.30319/csc.exe" /nologo /target:exe "/out:$out" /r:System.Windows.Forms.dll /r:System.Drawing.dll "$PSScriptRoot\PetTray.cs"
if($LASTEXITCODE){throw "PetTray build failed"}
