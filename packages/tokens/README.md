# Internal design tokens

Run `pnpm --filter @ckwag/elements-tokens run build` to regenerate CSS from
`tokens.json`. Use `pnpm tokens:sync` after replacing the Tokens Studio export.
This private workspace is not distributed. The Explorer reads `tokens.json` for
its catalog; the library stages `dist/tokens.css` during the build. Do not edit
the staged copy. After regenerating tokens, check the tracked changes in
`dist/`, run `pnpm tokens:check`, then rebuild the Explorer.

Blazor apps load the NuGet assets
`_content/Ckw.Elements.Blazor/tokens.css` and then `_content/Ckw.Elements.Blazor/styles.css`.
Use semantic tokens:

```css
.card {
  background: var(--background-card);
  color: var(--text-primary);
  border: var(--border-weight-s) solid var(--border-light);
  border-radius: var(--border-radius-s);
  padding: var(--spacing-l);
}
```

CKW also emits `--ckw-*` aliases for semantic color and typography variables. Prefer the prefixed aliases in new application CSS when you want to avoid collisions with existing app-level tokens; the original unprefixed names remain supported for compatibility.

## Typography

The official CSS utility API is the prefixed `ckw-text-*` class set:

```html
<h1 class="ckw-text-heading-l">Dashboard</h1>
<p class="ckw-text-body-m">Description text</p>
<span class="ckw-text-caption">Helper text</span>
```

For custom CSS, use semantic typography recipe variables:

```css
.title {
  font-family: var(--text-heading-l-font-family);
  font-size: var(--text-heading-l-font-size);
  font-weight: var(--text-heading-l-font-weight);
  line-height: var(--text-heading-l-line-height);
}
```

Legacy `.text-*` utilities and piece tokens such as `--heading-l-size` remain available.

## Font contract

Gotham is licensed and is not bundled with this package. Applications must provide their own licensed Gotham files using the family name `Gotham`. The token `--font-family-brand` includes a safe fallback stack:

```css
--font-family-brand: Gotham, 'Helvetica Neue', Arial, system-ui, sans-serif;
```

Recommended normal weights are `325` (Book), `500` (Medium), and `700` (Bold) when metric-emphasized typography is used. Use `font-display: swap` for UI text.
