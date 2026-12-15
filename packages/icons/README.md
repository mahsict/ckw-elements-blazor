# CKW Elements icon sources

The SVG inventory and Figma node manifest generate the native types in
`Ckw.Elements.Blazor.Icons`. These ship in the same package as the UI components.

```razor
@using Ckw.Elements.Blazor.Icons
<IconSearch />
<Icon Name="information" Title="Information" Size="20" />
```

Omit `Title` for decorative icons. Search by name or component in `/icons`.
The Explorer uses `IconCatalog.Metadata` for canonical names, component names
and Figma node IDs. Deprecated aliases still resolve through `Icon` but do not
appear in that list. Copying a tile yields the named Razor component.

Run `pnpm icons:generate` and `pnpm icons:check` after changing the source
inventory. See [CONTRIBUTING.md](CONTRIBUTING.md) for review and alias rules.
