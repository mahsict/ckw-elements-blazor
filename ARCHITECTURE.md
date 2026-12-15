# CKW Elements for Blazor

## Runtime

`Ckw.Elements.Blazor.slnx` builds a single multi-targeted Razor Class Library
and a local Interactive Server Explorer. Both the bUnit and Playwright projects
target .NET 10 and .NET 11. Applications reference the RCL, never the Explorer.
The RCL references `Microsoft.AspNetCore.App` and does not choose a render mode.
See [MIGRATION.md](MIGRATION.md) for host configuration and bindings.

`CkwComponent` handles CSS classes, unmatched attributes and element access.
`FieldControl<TValue>` distinguishes an explicitly supplied `Value` (even null)
from internal state, subscribes to the `EditContext` and reconciles browser
properties after render. Each field owns its references. `wwwroot/js/fields.js`
handles browser-only work: native reset and invalid events, indeterminate inputs,
popover positioning, keyboard focus, and observing segment sizes. The module
loads after interactive render, not on the prerender path. It disposes listeners
when the DOM node is removed or the component releases its JS reference.

## Design assets

```text
Tokens Studio → packages/tokens/tokens-raw.json → transform-tokens.mjs
  → tokens.json → build-tokens.mjs (Style Dictionary) → dist/tokens.css
Figma Ready icons → packages/icons/svg + aliases.json
  → scripts/generate-blazor-icons.mjs → Icons/Generated
  → scripts/generate-icon-code-connect.mjs → icons.figma.batch.json
```

The raw export is verbatim. Check in the transformed DTCG document, tracked
distribution outputs and generated icons so a source checkout builds offline
once the SDK and NuGet dependencies are present. `StageDesignAssets` copies
only token CSS to the RCL's ignored `wwwroot/tokens.css` before static asset
resolution. Component CSS lives directly under `wwwroot/css` and is imported
by `styles.css`. The layered entry points wrap the same files in `ckw-tokens`
and `ckw-elements`. Never load both pairs. `scripts/check-css-vars.mjs` verifies
component and Explorer variable references against token or local definitions.

Primitive values (colors, spacing, radii, border weights, shadows, gradients,
font families) back semantic roles such as `--interactive-primary`. Typography
uses desktop and mobile values under the same variables; the CSS media query
switches between modes. See [DESIGN.md](DESIGN.md), [PIPELINE.md](PIPELINE.md)
and [the token guide](packages/tokens/README.md).

`pnpm icons:sync --dry-run` compares Ready rows with the local SVG manifest.
The scheduled sync submits a branch for review. Code Connect uses generic
templates under `figma/` and `packages/icons/code-connect/` with the label
`Blazor` and HTML highlighting for Razor snippets. `pnpm figma:parse` checks
the mapping format, not Razor compilation. Publishing to Figma is manual.

## Explorer and validation

`ExampleCatalog` maps component families to compiled demos. Each demo is also
embedded as source, so the displayed Razor matches the running example.
The parameter tables use the public `[Parameter]` properties of the library.
The Explorer reads `tokens.json` from its output directory and serves a fixed
set of help documents copied at build/publish time. Fonts and logos belong
only to the documentation host; see [NOTICE](NOTICE).

Browser tests run against Kestrel on an OS-assigned loopback port per framework.
They exercise each example family, keyboard interaction, layout at two viewport
widths, circuit isolation and reconnection. Only the documented token pairs in
[KNOWN_ISSUES.md](KNOWN_ISSUES.md) are excluded from axe's contrast rule.
CI also verifies the NuGet archive against the asset sources. Normal builds
and PRs never publish; only a matching preview tag can trigger the separate
[release workflow](RELEASE.md).
