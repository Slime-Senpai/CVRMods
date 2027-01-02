#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")"

saved_file="release-hashes.txt"

if [[ "${1:-}" != "check" && "${1:-}" != "save" ]]; then
    echo "Usage: ./release.sh check|save"
    exit 1
fi

temp=$(mktemp -d)
trap 'rm -rf "$temp"' EXIT
mkdir -p release
rm -f release/*.dll

build() {
    dotnet build "$1" -c Release --no-incremental -v quiet --nologo -p:InstallToGame=false -o "$2" "${@:3}"
}

for project in $(git ls-files --cached --others --exclude-standard "*.csproj" | sort); do
    mod=$(basename "$project" .csproj)

    # Debug info can make the hash change when the code didn't so the hash comes from a build without it
    build "$project" "$temp/hash/$mod" -p:DebugType=none > "$temp/log" || { cat "$temp/log"; exit 1; }
    build "$project" "$temp/release/$mod" > "$temp/log" || { cat "$temp/log"; exit 1; }
    cp "$temp/release/$mod/$mod.dll" release/

    version=$(grep "MelonInfo(" "$(dirname "$project")/Main.cs" | cut -d '"' -f 2)
    hash=$(sha256sum "$temp/hash/$mod/$mod.dll" | cut -d " " -f 1)
    echo "$mod $version $hash" >> "$temp/hashes"

    read -r _ saved_version saved_hash < <(grep -s "^$mod " "$saved_file" || echo "- - -")

    if [[ "$saved_hash" == "-" ]]; then
        status="new"
    elif [[ "$hash" == "$saved_hash" ]]; then
        status="unchanged"
    elif [[ "$version" == "$saved_version" ]]; then
        status="changed, bump the version!"
    else
        status="updated from $saved_version"
    fi

    printf "%-16s %-8s %s\n" "$mod" "$version" "$status"
done

if [[ "$1" == "save" ]]; then
    cp "$temp/hashes" "$saved_file"

    while read -r mod version _; do
        sed -i -E "s/^(\| \[$mod\]\($mod\) \|) [^|]* \|/\1 $version |/" README.md
    done < "$saved_file"

    echo "Saved to $saved_file and README.md"
fi
