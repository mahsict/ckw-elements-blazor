# Release Process

This fork distributes **`Ckw.Elements.Blazor` previews via GitHub Packages**.
The publish job succeeded for `blazor-v0.1.0-preview.3`. This preview adds
keyboard search to a closed `Select` and moves component styles into the Razor
library. The [Explorer and migration changes](./.changeset/blazor-cutover.md)
are part of the same source revision. The Explorer is not part of the package.

After [configuring the feed](./MIGRATION.md#consumer-setup), pin that version
from the consuming project directory:

```sh
dotnet add package Ckw.Elements.Blazor --version 0.1.0-preview.3
```

For a newer tag, confirm the publish job succeeded before using its version.
The local Explorer and a successful CI build are not evidence of publication.

## Blazor Preview Package

The `Publish Blazor preview` workflow runs on pushes of `blazor-v*-preview.*`
tags in `mahsict/ckw-elements-blazor`, not on ordinary branch pushes or GitHub
Releases. It does not deploy the Explorer or publish to nuget.org.
The tag must exactly match the version in the Razor project. See
[publishing a new preview](#publishing-a-new-preview) for maintainer steps.

## Publishing a new preview

`Ckw.Elements.Blazor` targets GitHub Packages, not nuget.org. Enable Actions in
the fork before pushing a tag. No GitHub Release or merge to `main` is required.

Set a new `X.Y.Z-preview.N` version in `src/Ckw.Elements.Blazor/Ckw.Elements.Blazor.csproj`,
commit and push the tested source, then tag that commit:

```bash
version=$(dotnet msbuild src/Ckw.Elements.Blazor/Ckw.Elements.Blazor.csproj -getProperty:Version)
git tag "blazor-v$version"
git push origin "refs/tags/blazor-v$version:refs/tags/blazor-v$version"
```

`.github/workflows/publish-blazor.yml` checks the tag against the project,
checks Razor icons and CSS variables, builds and tests on both runtimes, and
packs the tested binaries. Before upload, `scripts/check-blazor-package.sh`
checks both assemblies, README and license files, compares the packaged CSS and
JS module with their sources, and rejects documentation fonts and images.
Only the publish job gets `packages: write`. It uses the automatic `GITHUB_TOKEN`
to push the exact artifact to `https://nuget.pkg.github.com/mahsict/index.json`.
Confirm the publish job succeeded before installing from the feed. Never move a
published tag or overwrite a version. For local installation see `MIGRATION.md`.

If GitHub requests maintainer approval, check the commit and approve the workflow
run. An `action_required` status does not mean the package was uploaded.
Document API changes and migration steps in `.changeset/`. The earlier npm notes
are historical; no tooling here publishes them.
