# CKW Elements icon sources

The SVG inventory and Figma node manifest generate the native types in
`Ckw.Elements.Blazor.Icons`. These ship in the same package as the UI components.

```razor
@using Ckw.Elements.Blazor.Icons
<IconSearch />
<Icon Name="information" Title="Information" Size="20" />
```

Omit `Title` for decorative icons. Search by name or component in `/icons`.
Run `pnpm icons:generate` and `pnpm icons:check` after changing the source
inventory. See [CONTRIBUTING.md](CONTRIBUTING.md) for review and alias rules.
