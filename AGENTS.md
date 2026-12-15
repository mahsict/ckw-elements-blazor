# AGENTS.md — CKW Elements for Blazor

Practical reference for AI coding agents. Read this first, then the doc that matches your task:

## Blazor workspace

Read `MIGRATION.md` for setup, API mappings and examples.
`Ckw.Elements.Blazor.slnx` targets net10.0/net11.0. Native components live in
`src/Ckw.Elements.Blazor`, the Interactive Server explorer in
`apps/Ckw.Elements.Explorer`, bUnit tests in `tests/Ckw.Elements.Blazor.Tests` and
browser tests in `tests/Ckw.Elements.Blazor.BrowserTests`.
Use the SDK selected by `global.json`. Run `dotnet build Ckw.Elements.Blazor.slnx -c Release` and
`dotnet test tests/Ckw.Elements.Blazor.Tests -c Release`; both runtimes are needed.
Browser tests (Playwright + axe, real Kestrel host):
`CKW_BROWSER_CHANNEL=chrome dotnet test tests/Ckw.Elements.Blazor.BrowserTests -c Release`.
`pnpm icons:check` verifies generated Razor icons and Figma mappings, and
`node scripts/check-css-vars.mjs` checks library and Explorer CSS against tokens and local definitions.
CI job `blazor` (`.github/workflows/ci.yml`) runs all of these plus `dotnet format --verify-no-changes`.
Do not edit `src/Ckw.Elements.Blazor/Icons/Generated` by hand.

Run `dotnet run --project apps/Ckw.Elements.Explorer -f net11.0 --launch-profile http`
to inspect `/`, `/components/{Name}`, `/usage`, `/icons` and `/foundations` at `http://localhost:5261`.
Preserve `InteractiveServer` at the host boundary. Follow `CkwComponent`,
`Forms/FieldControl.cs` and the existing Razor components for `ChildContent`,
PascalCase parameters, `@bind-Value` and `EditForm` integration. Add native playgrounds
under `Components/Examples`, register them in `ExampleCatalog.cs` and test each section.
After SVG or alias changes, run `pnpm icons:generate` and
include its generated files. For .NET-only work the tracked token CSS is sufficient.

The RCL owns component styles in `wwwroot/css/`. It stages generated token CSS
at build time; never edit `wwwroot/tokens.css` or `packages/tokens/dist` by hand. It must not
package documentation fonts or logos. No Syncfusion dependency or explorer
deployment is currently introduced. Only a matching `blazor-vX.Y.Z-preview.N` tag
triggers `.github/workflows/publish-blazor.yml` for GitHub Packages (see `RELEASE.md`).

| Task                             | Read                                                |
| -------------------------------- | --------------------------------------------------- |
| Blazor setup and API mapping     | `MIGRATION.md`, `src/Ckw.Elements.Blazor/README.md` |
| Library and token architecture   | `ARCHITECTURE.md`                                   |
| Token pipeline (German, non-dev) | `PIPELINE.md`                                       |
| Design identity and key tokens   | `DESIGN.md`                                         |
| Known bugs and constraints       | `KNOWN_ISSUES.md`                                   |
| Publishing and release channels  | `RELEASE.md`                                        |
| Consumer-facing agent docs       | `llms.txt`, `llms-full.txt`, `skills/*.md`          |

When docs disagree, the code wins: `src/`, `apps/`, `tests/`, `*.csproj`, `global.json`,
`packages/tokens/`, `packages/icons/`, `scripts/`, manifests and `.github/workflows/*`.
Fix the stale doc in the same pull request.

## Conventions

- Use two spaces, XML documentation for public C# APIs, and the existing `ckw-` CSS
  classes. Use semantic tokens, visible focus and native HTML where possible.
  Keep keyboard, screen-reader, forced-colors and reduced-motion behavior intact.
- Keep state per instance. Initialize browser interop only after interactive render,
  dispose subscriptions and observers, and never log field values.
- Run bUnit and the browser suite including axe. Only the documented contrast
  exceptions in `KNOWN_ISSUES.md` are permitted. Review visual baseline changes.
- Node 22+ and pinned pnpm are internal tooling only. Use `pnpm install --frozen-lockfile`,
  `pnpm assets:build`, `pnpm format:check`, `pnpm tokens:check`, `pnpm icons:check`
  and `pnpm figma:parse`. Keep a single `pnpm-lock.yaml`. Never edit SVG paths by hand.
- Check `dotnet format Ckw.Elements.Blazor.slnx --verify-no-changes`, pack using
  `dotnet pack src/Ckw.Elements.Blazor -c Release -o artifacts/packages` and run
  `bash scripts/check-blazor-package.sh`. Do not deploy the Explorer.

## Keeping docs in sync

- Update `README.md`, `MIGRATION.md`, the package README, `llms*.txt` and `skills/`
  when the corresponding setup or API changes. Update `figma/` templates for
  component API changes and record consumer-facing changes in `.changeset/`.
- The Explorer build copies `DESIGN.md`, `llms*.txt` and the guides in `skills/`
  to its output `Data/` directory. `Program.cs` exposes an explicit list of
  document names at the site root. Edit the originals, then rebuild to verify.
- `Components/Examples/*.razor` files are compiled and embedded for the source
  view. Keep section IDs in sync with `ExplorerTests.cs`. Register child types
  with their family in `ExampleCatalog.cs` so search and parameter tables include them.
