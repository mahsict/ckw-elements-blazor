# Blazor migration (in progress)

The new implementation lives in `src/Ckw.Elements.Blazor`. It targets .NET 10
and .NET 11 with Interactive Server. The existing React packages and Storybook
remain the comparison reference; this is **not yet a completed replacement**.
The preview package is for evaluation, not an assertion of visual or behavioral
parity. See [RELEASE.md](./RELEASE.md#blazor-preview-package) for tag-based publishing.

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

Only regenerate assets when needed. With Node >= 22 and pnpm >= 10, run
`pnpm install --frozen-lockfile` and `pnpm --filter @ckwag/elements-tokens run build`
to rebuild from `tokens.json`, or `pnpm tokens:sync` for a new Tokens Studio
export. After SVG or alias changes run `node scripts/generate-blazor-icons.mjs`.
Rebuild the solution after changing assets.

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

The CI job `blazor` in `.github/workflows/ci.yml` runs the icon and CSS
variable checks, `dotnet format --verify-no-changes`, the build, both test
projects on .NET 10 and 11, and a local pack (no publication).

The icon generator has a dependency-free drift check:

```sh
node scripts/generate-blazor-icons.mjs --check
```

## Consumer setup

`Ckw.Elements.Blazor` version `0.1.0-preview.2` was published to GitHub
Packages (`https://nuget.pkg.github.com/mahsict/index.json`).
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
dotnet add package Ckw.Elements.Blazor --version 0.1.0-preview.2
```

To build a package locally after the source assets and project have been built:

```sh
dotnet pack src/Ckw.Elements.Blazor -c Release -o artifacts/packages
dotnet add path/to/Consumer.csproj package Ckw.Elements.Blazor --version 0.1.0-preview.2 --source ./artifacts/packages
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
Select option values must be unique and nonempty; use the placeholder for no
selection. Segment values must be unique and each segment needs an accessible name.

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

## Outstanding cutover gates

- Rebuild the tokens and run `pnpm test` against the React reference when
  comparing behavior. Passing the two suites separately does not prove parity.
- The complete Storybook page/playground migration, visual regression baseline,
  and circuit-lifecycle coverage must pass before removing the old stack. Browser
  tests with axe cover the explorer pages and the Select, SegmentedControl,
  PasswordInput, Button and EditForm interactions; they are not yet the full
  per-story matrix of the React suite. Basic isolated package consumers have
  been exercised on both actual runtimes; that is not a complete parity review.
- The complete original variant/example matrix and remaining API edge cases
  still require parity review.
- The original npm/Figma/Pages workflows have not been cut over; CI runs the
  Blazor job next to the React checks. Keep the reference and limit publication
  to previews until the comparison is complete.

There is currently no Syncfusion dependency. No new Figma design, nuget.org
publication or explorer deployment has been performed.
