[CmdletBinding()]
param(
    [string] $SdkRoot = (Join-Path $env:LOCALAPPDATA 'Camera Control Studio SDKs/zoom-plugin-sdk-windows-7.2.0.3001')
)

$ErrorActionPreference = 'Stop'
$sdk = Join-Path (Resolve-Path -LiteralPath $SdkRoot).Path 'x64'
foreach ($required in 'export_h/ToolSuiteProxyInterface.h', 'lib/zToolSuiteIPCProxy.lib', 'bin/zToolSuiteIPCProxy.dll') {
    if (-not (Test-Path -LiteralPath (Join-Path $sdk $required) -PathType Leaf)) {
        throw "The Zoom Plugin SDK x64 package is missing $required."
    }
}

$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$msbuild = & $vswhere -latest -products '*' -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -find 'MSBuild\**\Bin\MSBuild.exe' |
    Select-Object -First 1
if (-not $msbuild) {
    throw 'Install Visual Studio Build Tools with Desktop development with C++ and MSVC v143.'
}

$source = Split-Path -Parent $PSScriptRoot
$artifactName = "ZoomShareTest-win-x64-$(Get-Date -Format 'yyyyMMdd-HHmmssfff')"
$artifactDir = Join-Path $source "artifacts/$artifactName"
$package = Join-Path $artifactDir 'ZoomShareTest'
New-Item -ItemType Directory -Path $package | Out-Null

Push-Location $source
try {
    & $msbuild (Join-Path $PSScriptRoot 'ZoomShareBridge.vcxproj') /nologo /v:minimal /p:Configuration=Release /p:Platform=x64 "/p:ZoomPluginSdkDir=$sdk"
    if ($LASTEXITCODE -ne 0) { throw 'The Zoom SDK bridge build failed.' }

    & dotnet build (Join-Path $PSScriptRoot 'ZoomShareTest.csproj') --configuration Release --output $package
    if ($LASTEXITCODE -ne 0) { throw 'The Zoom Share Test build failed.' }

    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'bin/native/ZoomShareBridge.dll') -Destination $package
    Get-ChildItem -LiteralPath (Join-Path $sdk 'bin') | Copy-Item -Destination $package -Recurse
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'README.md') -Destination $package
    $zip = Join-Path $artifactDir 'ZoomShareTest-win-x64.zip'
    Compress-Archive -LiteralPath $package -DestinationPath $zip
    Write-Output $zip
}
finally {
    Pop-Location
}
