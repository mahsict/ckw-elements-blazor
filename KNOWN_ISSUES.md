# CKW Elements for Blazor: constraints

## Token colour contrast below WCAG AA

Two combinations from the source design are below 4.5:1 for normal text:

| Surface                            | Pair                                      | Ratio  |
| ---------------------------------- | ----------------------------------------- | ------ |
| `BadgeStatus.Error`                | `--status-error-text` on `--status-error` | 4.28:1 |
| Select and InputField placeholders | `--text-tertiary` on `--background-input` | 3.05:1 |

`ExplorerTests` excludes only `.ckw-badge--error` and the Select placeholder
from the `color-contrast` rule. All other rules still inspect these elements.
Native `::placeholder` is not measured by axe. Keep visible labels and remove
the exclusions once the token pairs are corrected at the source.

## Browser and hosting requirements

- Use Interactive Server for events and JavaScript interop. Prerendering provides
  the initial markup, not the interactive behavior.
- Select uses the Popover API. Option values must be unique and nonempty;
  use `null` to clear a selection. Its hidden native field participates in form
  submission. An invalid required selection focuses the visible trigger instead
  of showing a native bubble on the hidden field. Provide validation text. Other
  invalid native controls in the same form may take focus.
- Use `@bind-Value` in `EditForm` or supply the matching `ValueExpression`.
  Model-owned controls must be reset by their parent. `Checkbox` uses `bool?`.
- Gotham is licensed separately. The animated brand spinner uses its original
  artwork colors; the inline spinner follows the current text color.

## Token build

Style Dictionary reports intentional collisions for mobile and desktop
typography. The responsive CSS uses media queries. The brand gradient is a
CSS gradient even though the source export labels it as a color.
