<div align="center">

<img src=".github/header_graphic_text.png" alt="CKW Elements – The CKW Design System for a harmonized and accessible user experience across digital touchpoints." width="100%" />

# CKW Elements for Blazor

**Native Razor components for Blazor Interactive Server on .NET 10 and 11**

[![License](https://img.shields.io/badge/license-Apache%202.0-green.svg)](./LICENSE)
[Package setup](./src/Ckw.Elements.Blazor/README.md) · [Migration](./MIGRATION.md) · [Architecture](./ARCHITECTURE.md) · [Contributing](#contributing)

</div>

---

## Quick Start

**`Ckw.Elements.Blazor`** is a native Razor Class Library. The package includes
components, icons, styles and design tokens. The local Blazor Explorer provides
interactive playgrounds, accessible examples, their Razor source and parameter tables.
Install a preview from GitHub Packages to use the library in an app, or run the
Explorer from source to try it without configuring a package feed.

### Use the NuGet preview

In a Blazor Web App configured for Interactive Server, [configure the authenticated GitHub Packages feed](./src/Ckw.Elements.Blazor/README.md#installation).
Run this from your app directory. You do not need Node, npm packages or React.

```sh
dotnet add package Ckw.Elements.Blazor --prerelease
```

`--prerelease` allows NuGet to select a preview. To reproduce a specific build,
replace it with `--version` and the published version from [RELEASE.md](./RELEASE.md).

Load the package styles in `Components/App.razor`, in this order:

```html
<link rel="stylesheet" href="_content/Ckw.Elements.Blazor/tokens.css" />
<link rel="stylesheet" href="_content/Ckw.Elements.Blazor/styles.css" />
```

Try this on an interactive page:

```razor
@using Ckw.Elements.Blazor

<InputField Label="Name" @bind-Value="name" />
<Button OnClick="Clear">Clear</Button>

@code {
    private string? name;
    private void Clear() => name = null;
}
```

See the [migration guide](./MIGRATION.md) for local packages, `EditForm`, icons and React-to-Razor API mappings.
WebAssembly and Auto are outside the preview's scope.

### Run the Explorer from source

Use the SDK specified by [global.json](./global.json). The checkout includes
generated icons and token CSS. No Node tooling is needed to run the Explorer.

```sh
git clone --branch feat/blazor-port https://github.com/mahsict/ckw-elements-blazor.git
cd ckw-elements-blazor
dotnet run --project apps/Ckw.Elements.Explorer -f net11.0 --launch-profile http
```

Open [localhost:5261](http://localhost:5261). The Explorer runs the checked-out
source, which may differ from the published preview. Use `-f net10.0` with the
.NET 10 runtime. See [MIGRATION.md](./MIGRATION.md#build-and-local-explorer)
for both test suites and asset regeneration.

### Explore the library

- [Components](http://localhost:5261/): search by name or description, including
  child components such as `CardHeader`. Try the [form with validation](http://localhost:5261/#forms).
- [Select playground](http://localhost:5261/components/Select#playground): focus
  the closed field, type `d` and press Enter to select Deutschland. Open
  **Razor-Code** to copy the complete example file, not a snapshot of your settings.
- [Icons](http://localhost:5261/icons): search by SVG name or Razor type and copy a snippet.
- [Design tokens](http://localhost:5261/foundations): filter by group or path and
  compare the desktop and mobile type scales using your own sample text.
- [Usage](http://localhost:5261/usage): find installation instructions, design
  guidance and plain-text resources for coding assistants.

## Components

| Purpose                | Components                                                                                                        |
| ---------------------- | ----------------------------------------------------------------------------------------------------------------- |
| Actions and navigation | `Button`, `TextLink`                                                                                              |
| Feedback               | `Badge`, `InlineMessage`, `LoadingSpinner`                                                                        |
| Composition            | `Card`, `CardHeader`, `CardTitle`, `CardDescription`, `CardContent`, `CardFooter`, `KeyValueList`, `KeyValueItem` |
| Forms and choices      | `InputField`, `PasswordInput`, `Checkbox`, `CheckboxGroup`, `RadioGroup`, `Select`, `SegmentedControl`            |

Each family has a `/components/{Name}` page. For example, the
[Card parameter tables](http://localhost:5261/components/Card#parameters)
include the header, title, description, content and footer.

## Token Architecture

```
Figma Variables
  └─ Tokens Studio ──▸ tokens-raw.json
                              │
                    transform-tokens.mjs
                              │
                              ▾
                        tokens.json (DTCG)
                              │
                     Style Dictionary v5
                              │
                  ┌───────────┴───────────┐
                  ▾                       ▾
            tokens.css              tokens.js
```

Tokens are organized in two layers:

- **Primitive** — Raw values for colors, spacing, radii and other design decisions
- **Semantic** — Purpose-driven references (`--interactive-primary`, `--text-secondary`, etc.)

The NuGet package includes the generated token CSS, not the internal JavaScript
exports. Component styles live in the [Razor library](./src/Ckw.Elements.Blazor/wwwroot/css).
See [ARCHITECTURE.md](./ARCHITECTURE.md) for the asset pipeline.

## Contributing

Read [AGENTS.md](AGENTS.md) before editing. Use .NET for application code
and tests. For the design pipeline, install Node 22+ and the pinned pnpm version,
then run `pnpm install --frozen-lockfile`, `pnpm assets:build`,
`pnpm icons:check` and `pnpm tokens:check`. See [PIPELINE.md](PIPELINE.md),
[icon guidelines](packages/icons/CONTRIBUTING.md) and [RELEASE.md](RELEASE.md).

## License

Licensed under the [Apache License, Version 2.0](./LICENSE).

**Excluded from the open-source license** (see [NOTICE](./NOTICE)):

| Asset                                               | Reason                                                 |
| --------------------------------------------------- | ------------------------------------------------------ |
| `apps/Ckw.Elements.Explorer/wwwroot/*logo*.svg`     | CKW AG trademarks                                      |
| `apps/Ckw.Elements.Explorer/wwwroot/fonts/Gotham-*` | Commercial font ([Monotype](https://www.monotype.com)) |
