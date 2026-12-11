#!/usr/bin/env sh
set -eu

script_dir=$(CDPATH= cd "$(dirname "$0")" && pwd)

command -v magick >/dev/null 2>&1 || {
    printf '%s\n' 'ImageMagick (magick) is required.' >&2
    exit 1
}
command -v zip >/dev/null 2>&1 || {
    printf '%s\n' 'The zip command is required.' >&2
    exit 1
}

mkdir -p "$script_dir/ArchiveWebsite-Server/Images"
color=$(od -An -N3 -tx1 /dev/urandom | tr -d '[:space:]')
magick -size 250x250 "xc:#$color" "$script_dir/ArchiveWebsite-Server/Images/ArchiveCatalog.png"

release_dir="$script_dir/ArchiveWebsite-Server/Storage/file/archive-catalog/v1-0-0"
mkdir -p "$release_dir"
cd "$release_dir"
printf '%s\n' 'This is a actual file' > file.txt
zip -q ArchiveCatalog-1.0.0.zip file.txt
rm file.txt

if command -v sha256sum >/dev/null 2>&1; then
    sha256sum ArchiveCatalog-1.0.0.zip > checksum.txt
elif command -v shasum >/dev/null 2>&1; then
    shasum -a 256 ArchiveCatalog-1.0.0.zip > checksum.txt
else
    printf '%s\n' 'A SHA-256 utility (sha256sum or shasum) is required.' >&2
    exit 1
fi