# Migrating from CKW Elements for React to Blazor

Replace the `@ckwag/elements`, `@ckwag/elements-icons` and `@ckwag/elements-tokens`
imports with one `Ckw.Elements.Blazor` NuGet reference. Remove their CSS imports
and use the library's static assets. The host must be a Blazor Web App; JSX,
React refs and Radix providers are not part of the Razor API. Use the local
Explorer instead of Storybook. The React workspace is no longer part of this
branch. The remaining Node tooling builds and checks design assets only.
See [RELEASE.md](./RELEASE.md) for a published version and installation command.

## Build and local explorer

Use the SDK selected by `global.json` on `feat/blazor-port`. The checkout
includes token CSS and generated Razor icons. For a normal build, run:

```sh
dotnet build Ckw.Elements.Blazor.slnx -c Release
dotnet run --project apps/Ckw.Elements.Explorer -c Release -f net11.0 --no-build --launch-profile http
```

Open [the Explorer](http://localhost:5261). Use `-f net10.0` with the
corresponding runtime installed. The Explorer prerenders by default and uses
Interactive Server, not WebAssembly or Auto. Select and SegmentedControl share
a browser module; Select requires the browser Popover API.

Only regenerate assets when needed. With Node >= 22 and the pnpm version pinned in `package.json`, run
`pnpm install --frozen-lockfile` and `pnpm --filter @ckwag/elements-tokens run build`
to rebuild from `tokens.json`, or `pnpm tokens:sync` for a new Tokens Studio
export. After SVG or alias changes run `pnpm icons:generate` to update both
Razor icons and Figma mappings. Component styles are maintained directly in
`src/Ckw.Elements.Blazor/wwwroot/css/`. Only `wwwroot/tokens.css` is staged
by MSBuild. Rebuild the solution after changing assets or Explorer guides.

## Tests

Install both ASP.NET Core runtimes to run each suite on both frameworks:

```sh
dotnet test tests/Ckw.Elements.Blazor.Tests -c Release
```

When a target runtime is unavailable, tests can run with an isolated runtime
pack rather than changing the machine's global runtime installation:

```sh
dotnet test tests/Ckw.Elements.Blazor.Tests -c Release -r linux-x64 -p:SelfContained=true
```

Browser tests start the explorer on a real Kestrel port and drive it with
Microsoft.Playwright, with axe-core accessibility checks (colour contrast
included, apart from the two token pairs documented in `KNOWN_ISSUES.md`).
Use an installed Chrome via `CKW_BROWSER_CHANNEL=chrome`, or install the
Playwright Chromium build once with
`pwsh tests/Ckw.Elements.Blazor.BrowserTests/bin/Release/net11.0/playwright.ps1 install chromium`:

```sh
CKW_BROWSER_CHANNEL=chrome dotnet test tests/Ckw.Elements.Blazor.BrowserTests -c Release
```

The `blazor` job in `.github/workflows/ci.yml` checks formatting, rebuilds
tokens and checks for drift, validates CSS variables and parses Code Connect
mappings. It builds and tests on .NET 10 and 11, then packs and checks the
local NuGet archive without publishing it.

To check generated icon files and CSS references without installing the
Node workspace dependencies, run:

```sh
node scripts/generate-blazor-icons.mjs --check
node scripts/generate-icon-code-connect.mjs --check
node scripts/check-css-vars.mjs
```

## Consumer setup

Install `Ckw.Elements.Blazor` from GitHub Packages
(`https://nuget.pkg.github.com/mahsict/index.json`).
The feed requires authentication even for public packages: use a
personal access token (classic) with `read:packages`. Reference it from
`nuget.config` through environment variables instead of storing the token:

```xml
<configuration>
  <packageSources>
    <add key="ckw-github" value="https://nuget.pkg.github.com/mahsict/index.json" />
  </packageSources>
  <packageSourceCredentials>
    <ckw-github>
      <add key="Username" value="%GITHUB_USER%" />
      <add key="ClearTextPassword" value="%GITHUB_PACKAGES_TOKEN%" />
    </ckw-github>
  </packageSourceCredentials>
</configuration>
```

Set both variables and run in the consuming app directory:

```sh
dotnet add package Ckw.Elements.Blazor --prerelease
```

Alternatively, from the repository root, pack the Release build above and
check the archive. Replace the consumer path with your app's project file.
The version comes from the local project, not the GitHub Packages feed:

```sh
dotnet pack src/Ckw.Elements.Blazor -c Release --no-build -o artifacts/packages
bash scripts/check-blazor-package.sh
version=$(dotnet msbuild src/Ckw.Elements.Blazor/Ckw.Elements.Blazor.csproj -getProperty:Version)
dotnet add path/to/Consumer.csproj package Ckw.Elements.Blazor --version "$version" --source "$PWD/artifacts/packages"
```

Import `Ckw.Elements.Blazor` and `Ckw.Elements.Blazor.Icons` in `_Imports.razor`.
Load `_content/Ckw.Elements.Blazor/tokens.css` before
`_content/Ckw.Elements.Blazor/styles.css`. Use paths relative to the host's base
path. Configure Interactive Server in the host, not on individual components.
The [package README](./src/Ckw.Elements.Blazor/README.md#application-setup)
shows a complete page example. See [Program.cs](./apps/Ckw.Elements.Explorer/Program.cs)
and [App.razor](./apps/Ckw.Elements.Explorer/Components/App.razor) for a working host.
An installed NuGet package contains its static web assets and does not run Node.

Gotham fonts and CKW logos are not library assets. Consumers must provide fonts
under their own applicable licenses; the existing NOTICE remains authoritative.

## API translation

| React                                          | Blazor                                                        |
| ---------------------------------------------- | ------------------------------------------------------------- |
| `children`                                     | `ChildContent`                                                |
| `className`                                    | `Class`                                                       |
| `variant="primary"`                            | `Variant="ButtonVariant.Primary"`                             |
| `value` / `onValueChange`                      | `Value` / `ValueChanged`, usually `@bind-Value`               |
| `defaultValue`                                 | `DefaultValue` when `Value` is omitted                        |
| Checkbox `checked`                             | Nullable boolean `Value`; `null` means indeterminate          |
| Checkbox native submitted `value`              | `SubmissionValue`                                             |
| `open` / `onOpenChange`                        | `Open` / `OpenChanged`, or `@bind-Open`                       |
| `visible` / `onVisibilityChange`               | `Visible` / `VisibleChanged`, or `@bind-Visible`              |
| `onClick`                                      | `OnClick`                                                     |
| React ref                                      | Component reference and `FocusAsync()` / `Element`            |
| TextLink `asChild`                             | `LinkTemplate` with attributes and accessible content         |
| Rich labels/descriptions/icons                 | Named RenderFragment content                                  |
| Native `aria-*`, `data-*` and other attributes | Unmatched attributes, preserving the control/root destination |

Explicit `Value`, `Open`, or `Visible` means the parent owns that state, including
an explicit null value. A callback alone does not make a component parent-owned.
Unbound components maintain internal state initialized from their default.

Inside an `EditForm`, use `@bind-Value` to provide the field expression. When
passing `Value` and `ValueChanged` separately, also provide `ValueExpression`.
Validation messages and modified state come from the EditContext. Explicit
`ErrorText` takes precedence. Standalone fields do not require an EditForm.

```razor
<EditForm Model="model" FormName="contact">
    <DataAnnotationsValidator />
    <InputField Label="Name" @bind-Value="model.Name" />
    <Checkbox Label="Akzeptieren" @bind-Value="model.Accepted" />
    <Button Type="submit">Speichern</Button>
</EditForm>

@code {
    private readonly Contact model = new();

    private sealed class Contact
    {
        public string? Name { get; set; }
        public bool? Accepted { get; set; } = false;
    }
}
```

`model.Accepted` is `bool?`. Native form resets restore unbound defaults;
bound forms remain model-owned and must reset their model explicitly.
Select option values must be unique and nonempty. Set the bound value to `null`
to show the placeholder. Typing while the trigger has focus opens the list and
focuses a matching option. Enter or Space commits it; Escape closes the list
without changing the previous selection. Segment values must be unique and each
segment needs an accessible name.

For router-aware links, use a template rather than React-style child cloning:

```razor
<TextLink Href="/invoices">
    <ChildContent>Rechnungen</ChildContent>
    <LinkTemplate Context="link">
        <NavLink @attributes="link.Attributes">@link.ChildContent</NavLink>
    </LinkTemplate>
</TextLink>
```

Apply both the attributes and content to preserve styling and accessibility.
Custom templates own their native element reference and focus behavior. Use
`tokens.layered.css` and `styles.layered.css` instead of the normal stylesheets
when your application uses cascade layers; do not load both sets.

## Components and examples

Open `/components/{ComponentName}` for the playground, examples, copyable source
and parameter table. The route uses the family name, not the child type. The
`#source` section contains the compiled demo's Razor source with imports;
it does not serialize live edits. `Card` includes its header, title, description, content and
footer; `Checkbox` includes `CheckboxGroup`; `KeyValueList` includes `KeyValueItem`.
The former `SegmentedControl` aliases `activeValue` and `onChange` are replaced
by `Value` and `ValueChanged`. Use `Segment`, `RadioGroupOption` and `SelectOption`
for choices. Use `IconCatalog.Metadata` instead of the JavaScript icon index.
Deprecated icon names still resolve, but new code should use the canonical names.

The test matrix in `ExplorerTests.cs` covers each original example route fragment.
The mobile and desktop geometry fixtures use measurements from the previous
implementation. Review UI changes at both widths before changing expectations.
