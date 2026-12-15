---
name: build-component
description: Build a CKW Elements component in Figma and as native Razor with CKW tokens, accessible interactions and Explorer examples.
---

# Build a CKW Elements Blazor component

Goal: the component is built **best practice** (not copied 1:1 from how MyCKW happens to draw it), uses **only CKW
tokens**, looks modern, and has been **compared with shadcn/ui** before it is built. Keep it lean: two stops where
Janosch decides, everything else runs through. Talk to Janosch in German.

Files: CKW Elements `wGx1Y74QZIsy40UATyN6bI` (design system), MyCKW Master `c9YVEJSeMNQpit3WcueMzj` (usage).
Reference section for structure and doc style: **Inline Message** (page `695:341`, frame `695:342`).

## 0. Consistency first

Before proposing anything, read the existing components in `src/Ckw.Elements.Blazor/Components/` and their Figma sections, and
the decisions log in memory (`project-component-decisions`). Reuse their naming, sizes, radii, focus ring, state
colours and doc structure. The design system must feel like one system; if a new component needs to break a shared
convention, say so and ask.

## 1. Benchmark and proposal (stop 1)

- Look at how MyCKW uses it (instances, states, edge cases) only to learn the **needs**, not the look.
- Compare with shadcn/ui (and its Radix primitive / the WAI-ARIA pattern for interactive components): anatomy,
  variants, sizes, states, keyboard and ARIA behaviour.
- Post a short comparison in chat: what MyCKW needs, what shadcn does, what we take over, what we do differently and
  why. Map Figma names to PascalCase parameters and typed enums (`Show Icon` → `ShowIcon`,
  `Status=Error` → `Status="BadgeStatus.Error"`).
- Where a real choice exists (look, variant set), build 2–3 options **directly in Figma** on the
  `🧪 Explorations` page of the CKW Elements file, labelled A/B/C, tokens only. Ask Janosch which one to take.

## 2. Figma component (stop 2)

- Build the component set with clean properties (Variant, Boolean, Text, Instance swap) and semantic layer names.
- Tokens only: colour variables, bound spacing, radius, border and size variables. No hex, no unbound numbers. If no
  token fits, ask.
- Doc section like Inline Message (doc chrome in `Documentation/specs-*`, `Examples` on
  `Background/background-canvas`), then run `../cleanup-figma-section/scripts/normalize-doc-layout.js`.
- Add a Change Log entry, screenshot the section and let Janosch approve.

## 3. Code

- Follow `AGENTS.md` and the native components. Use `CkwComponent` or `FieldControl<TValue>`,
  Razor fragments, `EventCallback`, unmatched attributes and semantic tokens.
- Add the stylesheet in `wwwroot/css` and import it in `styles.css`. Add an example to
  `apps/Ckw.Elements.Explorer/Components/Examples` and register it in `ExampleCatalog.cs`.
- Place the generic Code Connect template in `figma/` with `// url=`, `// source=` and
  `// component=` pointing to Figma and Razor. Run `pnpm figma:parse` locally; do not publish.
- Verify the design in the Explorer, keyboard navigation, focus, forced colors, reduced
  motion, bUnit and Playwright/axe on both target frameworks. Update the public docs.
