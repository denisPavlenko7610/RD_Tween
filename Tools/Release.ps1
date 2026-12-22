<#
Asset Store release tool for RD Tween.

  .\Tools\Release.ps1 -Show                 print the product version
  .\Tools\Release.ps1 -Check                validate the package, do not change anything
  .\Tools\Release.ps1 -Bump patch|minor|major [-NoBuild]
  .\Tools\Release.ps1 -Version 1.2.0 [-NoBuild]
  .\Tools\Release.ps1 [-Test]               rebuild the current version (-Test runs Edit Mode tests first)

A bump edits Tools/product.json, AssetStore/Listing.md and CHANGELOG.md (a new entry stub that you must fill in),
then validates and exports Build/<prefix>-<version>.unitypackage with Unity in batch mode. Close the project in the
Unity editor first (a project can be open in one editor only). Uploading stays manual: Tools > Asset Store > Uploader.
#>
param(
    [ValidateSet('major', 'minor', 'patch', 'none')]
    [string] $Bump = 'none',
    [string] $Version,
    [switch] $NoBuild,
    [switch] $Show,
    [switch] $Check,
    [switch] $Test,
    [string] $Unity
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 2

$Root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$ProductFile = Join-Path $PSScriptRoot 'product.json'
$Listing = Join-Path $Root 'AssetStore\Listing.md'
$VersionPattern = '^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)$'
$Utf8 = New-Object Text.UTF8Encoding($false)
$product = Get-Content -LiteralPath $ProductFile -Raw | ConvertFrom-Json
$current = [string] $product.version
if ($current -notmatch $VersionPattern) { throw "Current version '$current' is not MAJOR.MINOR.PATCH." }

function Write-Utf8([string] $path, [string] $text) { [IO.File]::WriteAllText($path, $text, $Utf8) }

function Get-NextVersion {
    if ($Version) {
        if ($Version -notmatch $VersionPattern) { throw "Version '$Version' is not MAJOR.MINOR.PATCH." }
        return $Version
    }
    $p = $current.Split('.') | ForEach-Object { [int] $_ }
    switch ($Bump) {
        'major' { return '{0}.0.0' -f ($p[0] + 1) }
        'minor' { return '{0}.{1}.0' -f $p[0], ($p[1] + 1) }
        'patch' { return '{0}.{1}.{2}' -f $p[0], $p[1], ($p[2] + 1) }
        default { return $current }
    }
}

function Set-Version([string] $next) {
    $text = [IO.File]::ReadAllText($ProductFile)
    Write-Utf8 $ProductFile ([regex]::Replace($text, '(?m)^(\s*"version"\s*:\s*")[^"]+(")', "`${1}$next`${2}", 1))

    $text = [IO.File]::ReadAllText($Listing)
    $text = [regex]::Replace($text, '(?m)^(- \*\*Version:\*\* ).+$', "`${1}$next", 1)
    $text = [regex]::Replace($text, '(?m)^## Release notes \(.+\)$', "## Release notes ($next)", 1)
    Write-Utf8 $Listing $text

    $changelog = Join-Path $Root ($product.assetRoot + '\CHANGELOG.md')
    $text = [IO.File]::ReadAllText($changelog)
    if ($text -notmatch "(?m)^## $([regex]::Escape($next))\s*$") {
        $entry = "## $next`n`n- TODO: describe the changes.`n`n"
        $text = ([regex] '(?m)^## ').Replace($text, [System.Text.RegularExpressions.MatchEvaluator] { param($m) $entry + '## ' }, 1)
        Write-Utf8 $changelog $text
        Write-Output "CHANGELOG.md: added a $next entry. Replace the TODO line before publishing."
    }
}

function Get-PngSize([string] $path) {
    $b = [IO.File]::ReadAllBytes($path)
    if ($b.Length -lt 24 -or $b[1] -ne 0x50) { return $null }
    $w = [int] $b[18] * 256 + [int] $b[19]; $h = [int] $b[22] * 256 + [int] $b[23]
    return @($w, $h)
}

function Test-Package([string] $expected) {
    $errors = New-Object Collections.Generic.List[string]
    $warnings = New-Object Collections.Generic.List[string]
    $base = Join-Path $Root $product.assetRoot
    if (-not (Test-Path -LiteralPath $base)) { throw "Missing $($product.assetRoot)." }

    # Version consistency
    if ((Get-Content -LiteralPath $ProductFile -Raw | ConvertFrom-Json).version -ne $expected) { $errors.Add('product.json version differs.') }
    $listingText = [IO.File]::ReadAllText($Listing)
    if ($listingText -notmatch "(?m)^- \*\*Version:\*\* $([regex]::Escape($expected))\s*$") { $errors.Add("Listing.md Version is not $expected.") }
    $changelogText = [IO.File]::ReadAllText((Join-Path $base 'CHANGELOG.md'))
    if ($changelogText -notmatch "(?m)^## $([regex]::Escape($expected))\s*$") { $errors.Add("CHANGELOG.md has no '## $expected' entry.") }
    if ($changelogText -match 'TODO') { $errors.Add('CHANGELOG.md still contains TODO.') }

    # Required files
    foreach ($f in $product.requiredFiles) { if (-not (Test-Path -LiteralPath (Join-Path $base $f))) { $errors.Add("Missing required file: $f") } }

    # Files, metas, forbidden content, path length
    $files = Get-ChildItem -LiteralPath $base -Recurse -Force
    $guids = @{}
    foreach ($item in $files) {
        $rel = $item.FullName.Substring($Root.Length + 1).Replace('\', '/')
        if ($item.Extension -eq '.meta') {
            $target = $item.FullName.Substring(0, $item.FullName.Length - 5)
            if (-not (Test-Path -LiteralPath $target)) { $errors.Add("Orphan meta: $rel") }
            $m = [regex]::Match([IO.File]::ReadAllText($item.FullName), '(?m)^guid: ([0-9a-f]{32})')
            if (-not $m.Success) { $errors.Add("No guid in $rel"); continue }
            if ($guids.ContainsKey($m.Groups[1].Value)) { $errors.Add("Duplicate guid in $rel and $($guids[$m.Groups[1].Value])") }
            $guids[$m.Groups[1].Value] = $rel
            continue
        }
        if (-not (Test-Path -LiteralPath ($item.FullName + '.meta'))) { $errors.Add("Missing meta: $rel") }
        if ($product.forbiddenExtensions -contains $item.Extension.ToLowerInvariant()) { $errors.Add("Forbidden file type: $rel") }
        if ($product.forbiddenNames -contains $item.Name) { $errors.Add("Forbidden file: $rel") }
        if ($rel.Length -gt $product.maxAssetPathLength) { $errors.Add("Path longer than $($product.maxAssetPathLength): $rel") }
    }

    # Assembly definition references
    $asmdefs = @{}
    Get-ChildItem -LiteralPath $base -Recurse -Filter *.asmdef | ForEach-Object {
        $json = Get-Content -LiteralPath $_.FullName -Raw | ConvertFrom-Json
        $guid = [regex]::Match([IO.File]::ReadAllText($_.FullName + '.meta'), '(?m)^guid: ([0-9a-f]{32})').Groups[1].Value
        $asmdefs[$json.name] = $guid
    }
    Get-ChildItem -LiteralPath $base -Recurse -Filter *.asmdef | ForEach-Object {
        $json = Get-Content -LiteralPath $_.FullName -Raw | ConvertFrom-Json
        foreach ($ref in @($json.references)) {
            if ($ref -like 'GUID:*') { if (-not $guids.ContainsKey($ref.Substring(5))) { $errors.Add("$($json.name): unknown GUID reference $ref") } }
            elseif (-not $asmdefs.ContainsKey($ref) -and $ref -notmatch '^(UnityEngine|UnityEditor|Unity\.)') { $errors.Add("$($json.name): unknown reference $ref") }
        }
    }

    # Media
    $media = Join-Path $Root 'AssetStore\Media'
    foreach ($k in 'icon', 'card', 'cover') {
        $file = Join-Path $media "$($product.outputPrefix)_$k.png"
        if (-not (Test-Path -LiteralPath $file)) { $errors.Add("Missing media: $k"); continue }
        $size = Get-PngSize $file; $want = $product.media.$k
        if ($null -eq $size -or $size[0] -ne $want[0] -or $size[1] -ne $want[1]) { $errors.Add("Media $k must be $($want[0])x$($want[1]).") }
    }
    $shots = @(Get-ChildItem -LiteralPath $media -Filter '*_screenshot_*.png' -ErrorAction SilentlyContinue)
    if ($shots.Count -lt 3) { $errors.Add('At least 3 screenshots are required.') }
    foreach ($s in $shots) { $size = Get-PngSize $s.FullName; if ($null -eq $size -or $size[0] -lt $product.media.screenshotMinWidth) { $errors.Add("Screenshot narrower than $($product.media.screenshotMinWidth)px: $($s.Name)") } }

    # Working tree state
    if (Get-Command git -ErrorAction SilentlyContinue) {
        $dirty = git -C $Root status --porcelain 2>$null
        if ($dirty) { $warnings.Add('Uncommitted changes: commit before tagging the release.') }
    }

    foreach ($w in $warnings) { Write-Output "WARNING: $w" }
    foreach ($e in $errors) { Write-Output "ERROR: $e" }
    if ($errors.Count -gt 0) { throw "Validation failed with $($errors.Count) error(s)." }
    Write-Output "Validation passed: $($files.Count) entries, $($guids.Count) guids, $($asmdefs.Count) assemblies, $($shots.Count) screenshots."
}

function Find-Unity {
    if ($Unity) { return $Unity }
    $editor = ([regex]::Match([IO.File]::ReadAllText((Join-Path $Root 'ProjectSettings\ProjectVersion.txt')), 'm_EditorVersion: (\S+)')).Groups[1].Value
    foreach ($candidate in @($product.unity, $editor)) {
        $path = "C:\Program Files\Unity\Hub\Editor\$candidate\Editor\Unity.exe"
        if (Test-Path -LiteralPath $path) { return $path }
    }
    throw "Unity $($product.unity) was not found. Pass -Unity <path to Unity.exe>."
}

function Invoke-Unity([string] $exe, [string[]] $arguments, [string] $log) {
    if (Test-Path -LiteralPath (Join-Path $Root 'Temp\UnityLockfile')) {
        try { [IO.File]::Open((Join-Path $Root 'Temp\UnityLockfile'), 'Open', 'ReadWrite', 'None').Close() }
        catch { throw 'The project is open in a Unity editor. Close it, or run the build from another editor session.' }
    }
    $p = Start-Process -FilePath $exe -ArgumentList $arguments -Wait -PassThru -NoNewWindow
    if ($p.ExitCode -ne 0) { throw "Unity exited with code $($p.ExitCode). See $log" }
    if (Select-String -LiteralPath $log -Pattern 'error CS\d+' -Quiet) { throw "Compilation errors. See $log" }
}

if ($Show) { Write-Output "Product version: $current"; return }
if ($Check) { Test-Package $current; return }

# A project that links this package writes *.gen.csproj into it. They are regenerated, so drop them before packing.
Get-ChildItem -LiteralPath (Join-Path $Root $product.assetRoot) -Recurse -File |
    Where-Object { $_.Name -like '*.gen.csproj' -or $_.Name -like '*.gen.csproj.meta' } |
    ForEach-Object { Remove-Item -LiteralPath $_.FullName -Force; Write-Output "Removed generated file: $($_.Name)" }

$next = Get-NextVersion
if ($next -ne $current) { Set-Version $next; Write-Output "Product version: $current -> $next" }
else { Write-Output "Product version: $current (unchanged)" }

Test-Package $next
if ($NoBuild) { return }

$unityExe = Find-Unity
$buildDir = Join-Path $Root 'Build'
New-Item -ItemType Directory -Force -Path $buildDir | Out-Null
$logDir = Join-Path $Root 'Logs'
New-Item -ItemType Directory -Force -Path $logDir | Out-Null

if ($Test) {
    $log = Join-Path $logDir 'release-tests.log'
    Invoke-Unity $unityExe @('-batchmode', '-nographics', '-projectPath', "`"$Root`"", '-runTests', '-testPlatform', 'EditMode', '-testResults', "`"$(Join-Path $logDir 'release-tests.xml')`"", '-logFile', "`"$log`"") $log
    Write-Output 'Edit Mode tests passed.'
}

$package = Join-Path $buildDir "$($product.outputPrefix)-$next.unitypackage"
$log = Join-Path $logDir 'release-export.log'
if (Test-Path -LiteralPath $package) { Remove-Item -LiteralPath $package -Force }
Invoke-Unity $unityExe @('-batchmode', '-nographics', '-quit', '-projectPath', "`"$Root`"", '-exportPackage', "`"$($product.assetRoot)`"", "`"$package`"", '-logFile', "`"$log`"") $log
if (-not (Test-Path -LiteralPath $package)) { throw "Export finished but $package was not created." }

Write-Output ''
Write-Output "Package: $package ($([math]::Round((Get-Item -LiteralPath $package).Length / 1KB)) KB)"
Write-Output 'Next: Unity > Tools > Asset Store > Uploader > Pre-exported .unitypackage > Validate > Upload.'
