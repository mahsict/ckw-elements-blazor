#!/usr/bin/env bash
set -euo pipefail

version=$(dotnet msbuild src/Ckw.Elements.Blazor/Ckw.Elements.Blazor.csproj -getProperty:Version)
package="artifacts/packages/Ckw.Elements.Blazor.$version.nupkg"
unzip -tq "$package"
entries=$(unzip -Z1 "$package")
for entry in LICENSE NOTICE README.md lib/net{10,11}.0/Ckw.Elements.Blazor.dll; do
  grep -Fxq "$entry" <<< "$entries" || { echo "Missing $entry" >&2; exit 1; }
done
if grep -Ei '(^|/)(node_modules|fonts|logos)/|\.(woff2?|otf|ttf|svg|png|tsx?|jsx|env)$' <<< "$entries"; then
  echo "Unexpected documentation or source files in $package" >&2
  exit 1
fi

root=src/Ckw.Elements.Blazor/wwwroot
for file in "$root"/*.css "$root"/css/*/*.css "$root"/js/fields.js; do
  unzip -p "$package" "staticwebassets/${file#"$root"/}" | cmp "$file" -
done
unzip -p "$package" staticwebassets/tokens.css | cmp packages/tokens/dist/tokens.css -
