# Maintaining CKW Elements icons

## The icon standard

Every icon, new or old, must satisfy all of these. The right column says where it is enforced.

| Rule                                                                                       | Enforced by                                                             |
| ------------------------------------------------------------------------------------------ | ----------------------------------------------------------------------- |
| 24x24 canvas, glyph at most 20x20, 2px safe area on every side                             | check phase (Figma), audit, `generate-blazor-icons.mjs` (viewBox)       |
| Stroke width 1.67px with round caps and joins (outline icons)                              | check phase: live strokes are read, outlined artwork is measured        |
| One flat vector, no strokes left, no text, masks, gradients, images or effects             | check phase, audit, `generate-blazor-icons.mjs` (only `<path>` allowed) |
| One colour, bound to the Figma variable `Text/text-primary`; `fill="currentColor"` in code | place phase, audit, `generate-blazor-icons.mjs`                         |
| Name is kebab-case: `<noun>[-modifier][-direction][-circle][-filled]`                      | check phase (harmonises), audit, `generate-blazor-icons.mjs`            |
| `-filled` is always last, `-circle` before it, outline icons have no suffix                | check phase, audit                                                      |
| No duplicate names, no same-icon variants (word order, plural, near spelling)              | check phase, audit (the file system rules out two files with one name)  |
| Only icons with status _Ready_ reach the repo                                              | export script                                                           |
| Rows in the Figma index are alphabetical, one per component                                | place phase, audit                                                      |

Examples: `arrow-left-circle`, `arrow-left-circle-filled`, `chevron-large-down`, `shopping-cart`, `more-horizontal`.
Counter-examples: `ArrowLeft`, `arrow_left`, `filled-arrow-left`, `icon-search`, `search-outline`.

## Step by step

### Designer

1. Export the icon from Streamline Nova Line as SVG (20px icon, 2px padding). Custom-drawn icons are drawn on a copy of
   the "Size Calibration Guide" in Figma (24px canvas).
2. Drop the layer into the **Icon Dropzone** (or select the frame and paste with ⌘V). The layer name is only a hint.
3. Tell the icon maintainer. Nothing else is needed: names, strokes and sizes are checked later.

### Check and place in Figma (Claude skill)

The maintainer asks Claude to add the new icons. The skill runs two phases with `scripts/place-icons.js`:

- **check** changes no icon. It measures every dropped layer and writes a red/green feedback list under the dropzone
  (rejected icons stay with their reason). Typical rejections: stroke 1.5px instead of 1.67px, glyph larger than 20px,
  name already exists or looks like an existing icon, text or gradient inside the layer.
- **place** (after the maintainer agreed on names and on duplicates) flattens each icon into one vector, binds the colour
  variable, sets scaling constraints, files a clone of the template row alphabetically (new letter sections are created),
  and sets today's date and the status _Ready_ (the template row is already _Ready_). If nothing was rejected, the
  dropzone is emptied. As a last step Claude adds an entry to the Change Log in Figma (step 8 of the skill).

Claude never decides duplicates, replacements or renames on its own. It asks, with sizes and instance counts.

### Sync to code

The `Icons sync` workflow reads the Ready rows with `FIGMA_ACCESS_TOKEN`
(file content read) and opens a review PR. To inspect locally use
`pnpm icons:sync --dry-run` before `pnpm icons:sync`. Check the SVG diff,
alias inventory and `/icons` in the Explorer. No automatic merge or release.

Run `pnpm icons:generate` after source or alias changes. This generates Razor
components, metadata and Code Connect mappings. Verify with `pnpm icons:check`
and `pnpm figma:parse`. Never edit generated output directly. For renames add
the old name in `aliases.json` before removing its SVG. A deprecated Razor type
and the runtime alias remain until the next major release. Document changes in
`.changeset/` and include generated files in the same commit.

## File formats

**`svg/<name>.svg`** is written only by `import-svgs.mjs`. Flat, one `<path>` per shape, always `currentColor`:

```svg
<svg width="24" height="24" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg">
  <path fill-rule="evenodd" clip-rule="evenodd" d="M3.66667 12C…Z" fill="currentColor"/>
</svg>
```

**`svg/manifest.json`** lists every icon with the Figma component node id, sorted by name:
`[{ "name": "add", "figmaNodeId": "491:588" }, …]`. The id links an icon back to its component in Figma.

**`aliases.json`** maps deprecated names to current icons: `{ "plus": "add", "check-box": "check-box-filled" }`.

**Export text** (what `export-svgs.js` returns): one icon per line, tab separated:
`name<TAB>figmaNodeId<TAB><rule>:<d>[<TAB><rule>:<d>…]` where `<rule>` is `e` (evenodd) or `n` (nonzero).
In list mode the third field is the hash.

**Hash:** FNV-1a (32 bit, hex) over the path descriptors joined with `|`, for example `n:M…|e:M…`. The same function is
in `export-svgs.js` and `import-svgs.mjs`. Equal hashes mean identical artwork, which is how the sync knows what to
transfer and how it proves that nothing was altered on the way.
