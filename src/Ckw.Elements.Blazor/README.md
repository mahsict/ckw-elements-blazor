# CKW Elements for Blazor

Native Razor components, form controls, SVG icons and design tokens for .NET 10
and 11 Blazor Web Apps using Interactive Server. This preview does not target
WebAssembly or Auto. React remains the comparison reference during migration.

## Application setup

After [installation](#installation), set `InteractiveServer` at the application's
render boundary (for example, on `Routes` and `HeadOutlet` in `App.razor`).
The host must register interactive server services and endpoints and serve static
web assets. The components do not select a render mode themselves.
Add the namespaces to `_Imports.razor` or use them directly on an interactive page:

```razor
@using Ckw.Elements.Blazor
@using Ckw.Elements.Blazor.Icons

<InputField Label="Name" @bind-Value="name" />
<Button OnClick="Clear">
    <LeadingIcon><IconClose /></LeadingIcon>
    <ChildContent>Clear</ChildContent>
</Button>

@code {
    private string? name;
    private void Clear() => name = null;
}
```

Reference these assets in your application's head, in this order:

```html
<link rel="stylesheet" href="_content/Ckw.Elements.Blazor/tokens.css" />
<link rel="stylesheet" href="_content/Ckw.Elements.Blazor/styles.css" />
```

For cascade layers, use `tokens.layered.css` and `styles.layered.css` instead.
No Node or React is needed by NuGet consumers. Gotham fonts and CKW logo files
are not provided for reuse; see the packaged NOTICE. `Select` needs a browser
with Popover API support.

## Installation

Preview `0.1.0-preview.2` was published to GitHub Packages, not nuget.org.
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

With both environment variables set, run from your app directory:

```sh
dotnet add package Ckw.Elements.Blazor --version 0.1.0-preview.2
```

Alternatively, use the absolute path to the folder containing a locally built
`.nupkg` as `--source`. See the [source build and migration guide](https://github.com/mahsict/ckw-elements-blazor/blob/feat/blazor-port/MIGRATION.md).
