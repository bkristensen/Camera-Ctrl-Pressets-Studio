[CmdletBinding()]
param(
    [string]$IdentityName,
    [string]$Publisher,
    [string]$PublisherDisplayName,
    [string]$DisplayName,
    [string]$PackageVersion = '',
    [string]$MakeAppxPath = 'MakeAppx.exe'
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
if (-not $PackageVersion) {
    [xml]$properties = Get-Content -LiteralPath (Join-Path $root 'Directory.Build.props') -Raw
    $PackageVersion = [string]$properties.Project.PropertyGroup.FileVersion
}
$manifestPath = Join-Path $root 'packaging/msix/Package.appxmanifest'
if (-not (Test-Path -LiteralPath $manifestPath -PathType Leaf)) {
    $manifestPath = Join-Path $root 'packaging/msix/AppxManifest.xml'
}

[xml]$manifest = Get-Content -LiteralPath $manifestPath -Raw -Encoding UTF8
if (-not $PSBoundParameters.ContainsKey('IdentityName')) {
    $IdentityName = $manifest.Package.Identity.Name
}
if (-not $PSBoundParameters.ContainsKey('Publisher')) {
    $Publisher = $manifest.Package.Identity.Publisher
}
if (-not $PSBoundParameters.ContainsKey('PublisherDisplayName')) {
    $PublisherDisplayName = $manifest.Package.Properties.PublisherDisplayName
}
if (-not $PSBoundParameters.ContainsKey('DisplayName')) {
    $DisplayName = [string]$manifest.Package.Properties.DisplayName
}
if ([string]::IsNullOrWhiteSpace($DisplayName)) {
    throw 'Set the reserved Partner Center app name in Package/Properties/DisplayName or supply -DisplayName.'
}
if ($IdentityName -match 'REPLACE' -or $Publisher -match 'REPLACE' -or $PublisherDisplayName -match 'REPLACE') {
    throw 'Set the Partner Center identity in packaging/msix/Package.appxmanifest or supply the identity parameters.'
}
if ($IdentityName -notmatch '^[A-Za-z0-9.-]{3,50}$') {
    throw 'Use the exact Partner Center package Name.'
}
if ($Publisher -notmatch '^CN=' -or [string]::IsNullOrWhiteSpace($PublisherDisplayName)) {
    throw 'Publisher must be the exact Partner Center CN; display name is required.'
}
if ($PackageVersion -notmatch '^\d+\.\d+\.\d+\.0$') {
    throw 'Use a four-part Store version with final component 0.'
}
$parts = $PackageVersion.Split('.') | ForEach-Object { [int]$_ }
if (($parts | Where-Object { $_ -gt 65535 }).Count -gt 0 -or ($parts | Measure-Object -Sum).Sum -eq 0) {
    throw 'Invalid MSIX version.'
}
Push-Location $root
try {
    & "$PSScriptRoot/build.ps1"
    # Package an explicit x64 build; portable builds retain their original target.
    & dotnet build CameraControlStudio/CameraControlStudio.csproj -c Release --no-restore --disable-build-servers -m:1 -p:PlatformTarget=x64 -p:RuntimeIdentifier= -o artifacts/msix-bin --nologo
    if ($LASTEXITCODE -ne 0) { throw 'x64 build failed.' }
    $stage = Join-Path $root 'artifacts/msix-stage'
    if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
    New-Item -ItemType Directory -Path "$stage/Assets" -Force | Out-Null
    Copy-Item 'artifacts/msix-bin/Camera Control Studio.exe', 'artifacts/msix-bin/Camera Control Studio.exe.config', 'LICENSE', 'README.md' $stage
    Copy-Item 'artifacts/msix-bin/*.dll' $stage -Exclude 'WebView2Loader.dll'
    $loaderDirectory = Join-Path $stage 'runtimes/win-x64/native'
    New-Item -ItemType Directory -Path $loaderDirectory -Force | Out-Null
    Copy-Item 'artifacts/msix-bin/runtimes/win-x64/native/WebView2Loader.dll' $loaderDirectory
    Copy-Item '*.md' $stage
    Copy-Item 'docs' (Join-Path $stage 'docs') -Recurse
    $manifest.Package.Identity.SetAttribute('Name', $IdentityName)
    $manifest.Package.Identity.SetAttribute('Publisher', $Publisher)
    $manifest.Package.Identity.SetAttribute('Version', $PackageVersion)
    $manifest.Package.Properties.DisplayName = $DisplayName
    $manifest.Package.Properties.PublisherDisplayName = $PublisherDisplayName
    $ns = New-Object System.Xml.XmlNamespaceManager($manifest.NameTable)
    $ns.AddNamespace('uap','http://schemas.microsoft.com/appx/manifest/uap/windows10')
    $manifest.SelectSingleNode('//uap:VisualElements',$ns).SetAttribute('DisplayName',$DisplayName)
    [xml]$template = Get-Content -LiteralPath (Join-Path $root "packaging/msix/AppxManifest.xml") -Raw -Encoding UTF8
    $resources = $manifest.ImportNode($template.Package.Resources, $true)
    [void]$manifest.Package.ReplaceChild($resources, $manifest.Package.Resources)
    $manifest.Save((Join-Path $stage 'AppxManifest.xml'))
    Add-Type -AssemblyName System.Drawing
    $icon = [System.Drawing.Icon]::new((Join-Path $root 'CameraControlStudio/Assets/CameraControlStudio.ico'),256,256)
    $source = $icon.ToBitmap()
    try {
        foreach ($item in @(@('StoreLogo',50),@('Square44x44Logo',44),@('Square150x150Logo',150))) {
            $size = [int]$item[1]
            $bitmap = [System.Drawing.Bitmap]::new($size,$size)
            $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
            try {
                $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
                $graphics.DrawImage($source,0,0,$size,$size)
                $bitmap.Save((Join-Path $stage "Assets/$($item[0]).png"),[System.Drawing.Imaging.ImageFormat]::Png)
            } finally {
                $graphics.Dispose()
                $bitmap.Dispose()
            }
        }
    } finally {
        $source.Dispose()
        $icon.Dispose()
    }
    $output = Join-Path $root "artifacts/Camera-Control-Studio-$PackageVersion-x64.msix"
    & $MakeAppxPath pack /d $stage /p $output /o
    if ($LASTEXITCODE -ne 0) { throw 'MakeAppx packaging or manifest validation failed.' }
    Write-Host "Unsigned Store submission candidate: $output"
    Write-Host 'This is not a signed sideload installer. Follow docs/MSIX-AND-STORE.md before distribution.'
} finally {
    Pop-Location
}
