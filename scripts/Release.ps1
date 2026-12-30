# Run from PowerShell 7 on x64 Windows with the .NET 10 SDK.
[CmdletBinding()]
param([switch]$PackageOnly, [string]$OutputPath='artifacts')
$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$root = (Get-Location).Path
$out = Join-Path $root $OutputPath
$portable = Join-Path $out 'Portable'
$single = Join-Path $out 'Standalone'
$source = Join-Path $out 'Source'
New-Item $out,$source -ItemType Directory -Force | Out-Null
if (!$PackageOnly) {
    dotnet run --project tests -c Release
    if ($LASTEXITCODE) {throw 'Failed conversion tests'}
    $flags = @('publish','src','-c','Release','-r','win-x64','--self-contained','true','-p:DebugType=None')
    dotnet @flags -o $portable
    if ($LASTEXITCODE) {throw 'Portable publish failed'}
    dotnet @flags -o $single -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true
    if ($LASTEXITCODE) {throw 'Single-file publish failed'}
}
$cache = if ($env:NUGET_PACKAGES) {$env:NUGET_PACKAGES} else {Join-Path $HOME '.nuget/packages'}
$version = (Get-Content "$portable/KeyFlip.runtimeconfig.json" -Raw | ConvertFrom-Json).runtimeOptions.includedFrameworks |
    Where-Object name -eq 'Microsoft.NETCore.App' | Select-Object -ExpandProperty version
foreach ($dir in $single,$portable) {
    Copy-Item 'LICENSE','docs/GUIDE.md','src/Assets/OFL.txt' -Destination $dir -Force
    Copy-Item "$cache/microsoft.netcore.app.runtime.win-x64/$version/LICENSE.TXT" "$dir/DOTNET-LICENSE.txt" -Force
    Copy-Item "$cache/microsoft.netcore.app.runtime.win-x64/$version/THIRD-PARTY-NOTICES.TXT" $dir -Force
    Copy-Item "$cache/microsoft.windowsdesktop.app.runtime.win-x64/$version/LICENSE" "$dir/DESKTOP-LICENSE.txt" -Force
}
$files = Get-ChildItem src,tests,docs,scripts,.github -File -Recurse -Force |
    Where-Object { $_.FullName -notmatch '[\\/](bin|obj|__pycache__)[\\/]' }
$files += Get-Item .gitignore,LICENSE,README.md,README.en.md
foreach ($file in $files) {
    $relative = [IO.Path]::GetRelativePath($root, $file.FullName)
    $target = Join-Path $source $relative
    New-Item (Split-Path $target) -ItemType Directory -Force | Out-Null
    Copy-Item $file.FullName $target -Force
}
function Write-ReleaseArchive([string]$name, [hashtable]$entries) {
    $path = Join-Path $out $name
    $stream = [IO.File]::Open($path,[IO.FileMode]::Create)
    $zip = [IO.Compression.ZipArchive]::new($stream,[IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($prefix in $entries.Keys) {
            $folder = $entries[$prefix]
            foreach ($file in (Get-ChildItem $folder -Recurse -File -Force | Sort-Object FullName)) {
                $rel = [IO.Path]::GetRelativePath($folder,$file.FullName).Replace('\','/')
                $level = if ($file.Length -gt 60000000) {'NoCompression'} else {'Optimal'}
                [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$file.FullName,($prefix+$rel),$level) | Out-Null
            }
        }
    }
    finally {$zip.Dispose(); $stream.Dispose()}
}
Write-ReleaseArchive 'KeyFlip-Portable-win-x64.zip' @{'KeyFlip/'=$portable}
Write-ReleaseArchive 'KeyFlip-Source.zip' @{''=$source}
Write-ReleaseArchive 'KeyFlip-1.0.1-win-x64.zip' @{'Standalone/'=$single; 'Portable/'=$portable; 'Source/'=$source}
$hashes = foreach ($file in (Get-Item "$single/KeyFlip.exe","$out/KeyFlip-1.0.1-win-x64.zip","$out/KeyFlip-Portable-win-x64.zip","$out/KeyFlip-Source.zip")) {
    (Get-FileHash $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant()+'  '+[IO.Path]::GetRelativePath($out,$file.FullName).Replace('\','/')
}
$hashes | Set-Content "$out/SHA256SUMS.txt" -Encoding ascii
$hashes
