# Installs the SDK that global.json asks for into .dotnet, without touching the machine or needing admin rights.
$ErrorActionPreference = 'Stop'
$version = (Get-Content "$PSScriptRoot/global.json" -Raw | ConvertFrom-Json).sdk.version
$installer = Join-Path ([IO.Path]::GetTempPath()) 'dotnet-install.ps1'

Invoke-WebRequest 'https://dot.net/v1/dotnet-install.ps1' -OutFile $installer
if ((Get-AuthenticodeSignature $installer).Status -ne 'Valid') {
    throw 'The downloaded installer is not signed.'
}

& $installer -Version $version -InstallDir "$PSScriptRoot/.dotnet" -NoPath
