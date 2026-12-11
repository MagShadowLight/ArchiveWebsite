$ErrorActionPreference = 'Stop'

$serverRoot = Join-Path $PSScriptRoot 'ArchiveWebsite-Server'
$imageDirectory = Join-Path $serverRoot 'Images'
$releaseDirectory = Join-Path $serverRoot 'Storage/file/archive-catalog/v1-0-0'
$imagePath = Join-Path $imageDirectory 'ArchiveCatalog.png'
$zipName = 'ArchiveCatalog-1.0.0.zip'
$zipPath = Join-Path $releaseDirectory $zipName
$checksumPath = Join-Path $releaseDirectory 'checksum.txt'
$textPath = Join-Path $releaseDirectory 'file.txt'

if (-not (Get-Command magick -ErrorAction SilentlyContinue)) {
    throw 'ImageMagick (magick) is required. Install ImageMagick and ensure magick is on PATH.'
}

New-Item -ItemType Directory -Path $imageDirectory -Force | Out-Null
New-Item -ItemType Directory -Path $releaseDirectory -Force | Out-Null

$color = '{0:X6}' -f (Get-Random -Maximum 16777216)
& magick -size 250x250 "xc:#$color" $imagePath
if ($LASTEXITCODE -ne 0) {
    throw 'ImageMagick failed to create ArchiveCatalog.png.'
}

[System.IO.File]::WriteAllText($textPath, "This is a actual file`n", [System.Text.Encoding]::ASCII)
Compress-Archive -LiteralPath $textPath -DestinationPath $zipPath -Force
Remove-Item -LiteralPath $textPath

$hash = (Get-FileHash -LiteralPath $zipPath -Algorithm SHA256).Hash.ToLowerInvariant()
[System.IO.File]::WriteAllText($checksumPath, "$hash  $zipName`n", [System.Text.Encoding]::ASCII)