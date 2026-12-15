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

## Upstream React and npm releases

The rest of the npm process describes the inherited CKWAG workflows, not a
way to release Blazor. Publishing a GitHub Release `vX.Y.Z` sets the version
of all three public packages and publishes them to npm. Release notes are
hand-written Markdown files in `.changeset/`; the Changesets CLI is not
installed.

## Public npm packages

Only these packages are published to npm:

- `@ckwag/elements-tokens`
- `@ckwag/elements-icons`
- `@ckwag/elements`

`@ckwag/elements-storybook` is private documentation.

## npm pull request workflow

1. For public token, icon or component changes, add a note in
   `.changeset/<kebab-name>.md`:

   ```md
   ---
   '@ckwag/elements': minor
   ---

   What changed for consumers, and migration steps for breaking changes.
   ```

2. Choose the semver bump that matches the public contract change.
3. Run `pnpm release:validate` before opening or merging the pull request.

Documentation-only, Storybook-only and dev-dependency changes do not need a
note unless they affect package usage, exports, or release notes.

## npm distribution channels

| Channel | npm dist-tag | Trigger                          | Install command                   |
| ------- | ------------ | -------------------------------- | --------------------------------- |
| Stable  | `latest`     | GitHub Release (`v*` tag)        | `npm install @ckwag/elements`     |
| Dev     | `dev`        | Successful CI on `main`          | `npm install @ckwag/elements@dev` |

### Dev Channel

`publish-dev.yml` runs after a successful `CI` workflow on `main`, without
a package-path filter. Publication requires npm trusted publishing. The version format is
`<base>-dev.<short-sha>` (e.g. `0.1.0-dev.a3f7b2c`).

Install the latest development build:

```bash
npm install @ckwag/elements-tokens@dev @ckwag/elements-icons@dev @ckwag/elements@dev
```

The `dev` tag never overwrites `latest` — consumers using `npm install` without
an explicit tag always get the last stable release.

### Stable Channel

The `Release Packages` workflow (`.github/workflows/release-packages.yml`) runs
when a GitHub Release is published:

1. Pick the next version from the pending `.changeset/*.md` notes (highest
   bump wins; all three packages share one version).
2. Create a GitHub Release with tag `vX.Y.Z` on `main` and paste the notes
   into the release description.
3. The workflow sets `X.Y.Z` in all three `package.json` files (CI only, not
   committed), checks formatting and types, builds the packages, runs the
   component and story tests (`pnpm test`), validates the release and publishes
   them to npm under `latest`.

## Publishing a new preview

`Ckw.Elements.Blazor` targets GitHub Packages, not nuget.org. Enable Actions in
the fork before pushing a tag. Do **not** publish a GitHub Release for this tag:
that event belongs to the npm workflow.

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

## npm trusted publishing

Each public package must have a GitHub Actions trusted publisher configured on
npm for the workflow that publishes it. In each package's npm settings, add
the following publishers and enable **Allow npm publish**:

| Organization | Repository     | Workflow filename      | Environment |
| ------------ | -------------- | ---------------------- | ----------- |
| `CKWAG`      | `ckw-elements` | `publish-dev.yml`      | Leave empty |
| `CKWAG`      | `ckw-elements` | `release-packages.yml` | Leave empty |

New configurations expire unless their first publish succeeds within two days.
Set up the dev publishers shortly before merging a change to `main`, and the
stable publishers shortly before publishing a GitHub Release. GitHub Actions
publishes with npm provenance enabled; no npm publishing token is needed.

## Local npm validation

| Command                 | Purpose                                         |
| ----------------------- | ----------------------------------------------- |
| `pnpm release:build`    | Build tokens, icons and components              |
| `pnpm release:check`    | Validate release metadata and generated outputs |
| `pnpm release:pack`     | Dry-run npm package contents                    |
| `pnpm release:validate` | Full local release validation                   |

Never publish generated `dist/` files manually. The release workflow builds the
package outputs before validation and npm publishing.

## Icon Renames and Removals

Icon names are public API (`IconPlus`, `<Icon name="plus" />`). A renamed, merged or removed icon is a breaking
change for consumers even if it is unused in Figma.

- Add the old name to `packages/icons/aliases.json` pointing at the current icon. The alias keeps working as a
  deprecated export and in `iconComponents`, but it is not part of `IconName`, `iconNames` or `iconMetadata`.
- Release the change as `minor` and name the aliases in the changeset.
- Remove an alias only in the next **major** version, with a `major` changeset that lists the removed names.

New icons are a `minor` change. See `packages/icons/CONTRIBUTING.md` for the full process.
