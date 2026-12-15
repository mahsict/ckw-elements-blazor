# CKW Elements for Blazor

Native Razor components for .NET 10/11 Interactive Server. The migration is in
progress; the React source remains the comparison reference until parity passes.

```razor
@using Ckw.Elements.Blazor

<Button OnClick="Save" Loading="saving">Speichern</Button>
<InputField Label="Name" @bind-Value="name" />
```

Reference these assets in your application's head, in this order:

```html
<link rel="stylesheet" href="_content/Ckw.Elements.Blazor/tokens.css" />
<link rel="stylesheet" href="_content/Ckw.Elements.Blazor/styles.css" />
```

Choose `InteractiveServer` at the application's render boundary. Components do
not select a render mode themselves. No Node or React is needed by NuGet consumers.
Fonts and trademarks are not included in the package; use appropriately licensed
fonts in your application. See the repository NOTICE.

For source builds, generate the existing token CSS first. Run
`node scripts/generate-blazor-icons.mjs` when icon sources change, then
`dotnet build Ckw.Elements.Blazor.slnx`.

## Installation

For a local build, use the directory containing the `.nupkg` as the source:

```sh
dotnet add package Ckw.Elements.Blazor --version 0.1.0-preview.1 --source ./artifacts/packages
```

After the preview workflow succeeds, you can instead use GitHub Packages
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

```sh
dotnet add package Ckw.Elements.Blazor --version 0.1.0-preview.1
```
