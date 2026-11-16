# Copies the built plugin (dist\) into MusicBee's Plugins folder.
# Run `dotnet build -c Release` first, run this from an elevated PowerShell, then restart MusicBee.
param([string]$Plugins = 'C:\Program Files (x86)\MusicBee\Plugins')

$ErrorActionPreference = 'Stop'
Copy-Item (Join-Path $PSScriptRoot 'dist\*') $Plugins -Recurse -Force
Write-Host "Installed to $Plugins. Restart MusicBee, then check Edit > Preferences > Plugins."
