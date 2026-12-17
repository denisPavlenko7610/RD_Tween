param([string] $Project = (Get-Location).Path)

$ErrorActionPreference = 'Stop'

$source = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\Assets\RD\Tween'))
$sourceAssets = [IO.Path]::GetFullPath((Join-Path $source '..\..'))
$project = (Resolve-Path -LiteralPath $Project).Path
$assets = Join-Path $project 'Assets'
$rdFolder = Join-Path $assets 'RD'
$packageFolder = Join-Path $rdFolder 'Tween'
$folders = 'Runtime', 'Foundation', 'UGUI'
$ignoreLines = @(
	'/Assets/RD/Tween/Runtime/',
	'/Assets/RD/Tween/Foundation/',
	'/Assets/RD/Tween/UGUI/'
)

$projectVersion = Join-Path $project 'ProjectSettings\ProjectVersion.txt'
if (-not (Test-Path -LiteralPath $projectVersion -PathType Leaf))
{
	throw "Not a Unity project: $project"
}

$versionLine = [IO.File]::ReadAllLines($projectVersion) | Where-Object { $_ -match '^m_EditorVersion:\s*\d+' } | Select-Object -First 1
if (-not $versionLine -or [int] ([regex]::Match($versionLine, '^m_EditorVersion:\s*(\d+)').Groups[1].Value) -lt 6000)
{
	throw "RD.Tween requires Unity 6000.0 or newer: $project"
}

if (-not (Test-Path -LiteralPath $source -PathType Container))
{
	throw "RD.Tween sources not found: $source"
}

foreach ($folder in $folders)
{
	$sourceFolder = Join-Path $source $folder
	if (-not (Test-Path -LiteralPath $sourceFolder -PathType Container))
	{
		throw "Required source folder not found: $sourceFolder"
	}
	if (-not (Test-Path -LiteralPath "$sourceFolder.meta" -PathType Leaf))
	{
		throw "Required source metadata not found: $sourceFolder.meta"
	}
}

foreach ($directory in @($rdFolder, $packageFolder))
{
	$existing = Get-Item -LiteralPath $directory -Force -ErrorAction SilentlyContinue
	if ($existing -and -not $existing.PSIsContainer)
	{
		throw "Expected a directory or nothing: $directory"
	}
	if ($existing -and ($existing.Attributes -band [IO.FileAttributes]::ReparsePoint))
	{
		throw "Expected a regular directory or nothing: $directory"
	}
}

foreach ($folder in $folders)
{
	$link = Join-Path $packageFolder $folder
	$sourceFolder = [IO.Path]::GetFullPath((Join-Path $source $folder))
	$existing = Get-Item -LiteralPath $link -Force -ErrorAction SilentlyContinue
	if (-not $existing)
	{
		continue
	}
	if (-not ($existing.Attributes -band [IO.FileAttributes]::ReparsePoint) -or $existing.LinkType -ne 'Junction')
	{
		throw "Expected a junction or nothing: $link"
	}
	$targets = @($existing.Target | ForEach-Object { [IO.Path]::GetFullPath($_) })
	if ($sourceFolder -notin $targets)
	{
		throw "Junction points to a different source: $link"
	}
}

if (-not (Test-Path -LiteralPath $rdFolder))
{
	[void] [IO.Directory]::CreateDirectory($rdFolder)
}
if (-not (Test-Path -LiteralPath "$rdFolder.meta"))
{
	Copy-Item -LiteralPath (Join-Path $sourceAssets 'RD.meta') -Destination "$rdFolder.meta"
}

if (-not (Test-Path -LiteralPath $packageFolder))
{
	[void] [IO.Directory]::CreateDirectory($packageFolder)
}
if (-not (Test-Path -LiteralPath "$packageFolder.meta"))
{
	Copy-Item -LiteralPath "$source.meta" -Destination "$packageFolder.meta"
}

foreach ($folder in $folders)
{
	$link = Join-Path $packageFolder $folder
	$sourceFolder = [IO.Path]::GetFullPath((Join-Path $source $folder))
	if (-not (Test-Path -LiteralPath $link))
	{
		[void] (New-Item -ItemType Junction -Path $link -Target $sourceFolder)
		Write-Output "+ $link"
	}
	if (-not (Test-Path -LiteralPath "$link.meta"))
	{
		Copy-Item -LiteralPath "$sourceFolder.meta" -Destination "$link.meta"
	}
}

$ignore = Join-Path $project '.gitignore'
$present = if (Test-Path -LiteralPath $ignore) { [IO.File]::ReadAllLines($ignore) } else { @() }
$missing = @($ignoreLines | Where-Object { $_ -notin $present })
if ($missing)
{
	$separator = if ((Test-Path -LiteralPath $ignore) -and (Get-Item -LiteralPath $ignore).Length -gt 0) { [Environment]::NewLine } else { '' }
	$content = $separator + ($missing -join [Environment]::NewLine) + [Environment]::NewLine
	[IO.File]::AppendAllText($ignore, $content)
}

Write-Output "RD.Tween linked to $project"