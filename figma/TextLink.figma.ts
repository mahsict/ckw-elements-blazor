// url=https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements?node-id=2391-911
// source=src/Ckw.Elements.Blazor/Components/TextLink.razor
// component=TextLink
/// <reference types="@figma/code-connect/figma-types" />
import figma from 'figma';

const instance = figma.selectedInstance;

const label = instance.getString('Label');
const variant = instance.getEnum('Variant', {
  Standalone: 'standalone',
  Inline: 'inline',
});
const size = instance.getEnum('Size', {
  Large: 'large',
  Medium: 'medium',
  Small: 'small',
});
const showLeadingIcon = instance.getBoolean('Show Leading Icon');
const showTrailingIcon = instance.getBoolean('Show Trailing Icon');
const external = instance.getBoolean('External');

/** Returns the Code Connect snippet of a swapped icon, or a placeholder. */
function iconCode(propertyName: string, fallback: string) {
  const icon = instance.getInstanceSwap(propertyName);
  return icon && icon.type === 'INSTANCE' && icon.hasCodeConnect()
    ? icon.executeTemplate().example
    : fallback;
}

// Defaults (variant standalone, size large) are left out to keep the snippet short.
// Inline links take the paragraph font, so size is only written for standalone links.
const variantProp = variant === 'inline' ? ' Variant="TextLinkVariant.Inline"' : '';
const sizeProp =
  variant !== 'inline' && size && size !== 'large'
    ? ` Size="TextLinkSize.${size[0].toUpperCase() + size.slice(1)}"`
    : '';
const externalProp = external ? ' External' : '';

export default {
  example: figma.code`<TextLink Href="#"${variantProp}${sizeProp}${externalProp}>${
    showLeadingIcon
      ? figma.code`<LeadingIcon>${iconCode('Leading Icon', '<IconArrowLeft />')}</LeadingIcon>`
      : ''
  }${
    showTrailingIcon
      ? figma.code`<TrailingIcon>${iconCode('Trailing Icon', '<IconArrowRight />')}</TrailingIcon>`
      : ''
  }<ChildContent>${label}</ChildContent></TextLink>`,
  imports: ['@using Ckw.Elements.Blazor', '@using Ckw.Elements.Blazor.Icons'],
  id: 'text-link',
  metadata: {
    nestable: true,
  },
};
