# Release Process

This fork distributes **`Ckw.Elements.Blazor` previews via GitHub Packages**.
The publish job succeeded for `blazor-v0.1.0-preview.2`. See
[consumer setup](./MIGRATION.md#consumer-setup) to install it. A tag on its own
does not prove that a package was published.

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
checks assets, builds and tests on both runtimes, and packs the tested binaries.
Only the publish job gets `packages: write`. It uses the automatic `GITHUB_TOKEN`
to push the exact artifact to `https://nuget.pkg.github.com/mahsict/index.json`.
Confirm the publish job succeeded before installing from the feed. Never move a
published tag or overwrite a version. For local installation see `MIGRATION.md`.

If GitHub requests maintainer approval, check the commit and approve the workflow
run. An `action_required` status does not mean the package was uploaded.
Document API changes and migration steps in `.changeset/`. The earlier npm notes
are historical; no tooling here publishes them.
