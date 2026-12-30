#!/usr/bin/env bash
# Adjusts a published build for GitHub Pages, where the site lives in a subfolder.
# Usage: prepare-pages.sh <published wwwroot> <base path, such as /robopuzzle/>
set -euo pipefail
site="$1"
base="$2"

sed "s|<base href=\"/\" />|<base href=\"$base\" />|" "$site/index.html" > "$site/index.tmp"
mv "$site/index.tmp" "$site/index.html"
grep -q "<base href=\"$base\" />" "$site/index.html"

# Pre-compressed copies still hold the old base path.
rm -f "$site/index.html.br" "$site/index.html.gz"

# GitHub Pages serves files, not routes. A real page at each address means that
# refreshing works without a 404. Unknown addresses fall back to 404.html.
for route in about level/1 level/2 level/3 level/4 level/5 level/6 level/7 level/8; do
  mkdir -p "$site/$route"
  cp "$site/index.html" "$site/$route/index.html"
done
cp "$site/index.html" "$site/404.html"
