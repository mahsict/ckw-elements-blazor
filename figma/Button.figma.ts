// url=https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements?node-id=828-433
// source=src/Ckw.Elements.Blazor/Components/Button.razor
// component=Button
/// <reference types="@figma/code-connect/figma-types" />
import figma from 'figma';

const instance = figma.selectedInstance;

const label = instance.getString('Label');
const variant = instance.getEnum('Variant', {
  Primary: 'primary',
  Secondary: 'secondary',
  Tertiary: 'tertiary',
});
const size = instance.getEnum('Size', {
  Large: 'large',
  Medium: 'medium',
  Small: 'small',
});
const disabled = instance.getEnum('State', { Disabled: true });
const loading = instance.getEnum('State', { Loading: true });
const showLeadingIcon = instance.getBoolean('Show Leading Icon');
const showTrailingIcon = instance.getBoolean('Show Trailing Icon');
const icon = instance.getInstanceSwap('Icon');
const iconCode =
  icon && icon.type === 'INSTANCE' && icon.hasCodeConnect()
    ? icon.executeTemplate().example
    : '<IconPlaceholder />';

// Defaults (variant primary, size large) are left out to keep the snippet short.
const variantProp =
  variant && variant !== 'primary'
    ? ` Variant="ButtonVariant.${variant[0].toUpperCase() + variant.slice(1)}"`
    : '';
const sizeProp =
  size && size !== 'large' ? ` Size="ButtonSize.${size[0].toUpperCase() + size.slice(1)}"` : '';
const disabledProp = disabled ? ' Disabled' : '';
const loadingProp = loading ? ' Loading' : '';

export default {
  example: figma.code`<Button${variantProp}${sizeProp}${disabledProp}${loadingProp}>${
    showLeadingIcon ? figma.code`<LeadingIcon>${iconCode}</LeadingIcon>` : ''
  }${showTrailingIcon ? figma.code`<TrailingIcon>${iconCode}</TrailingIcon>` : ''}<ChildContent>${label}</ChildContent></Button>`,
  imports: ['@using Ckw.Elements.Blazor', '@using Ckw.Elements.Blazor.Icons'],
  id: 'button',
  metadata: {
    nestable: true,
  },
};
