// url=https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements?node-id=2330-190
// source=src/Ckw.Elements.Blazor/Components/Badge.razor
// component=Badge
/// <reference types="@figma/code-connect/figma-types" />
import figma from 'figma';

const instance = figma.selectedInstance;

const label = instance.getString('Label');
const status = instance.getEnum('Status', {
  Neutral: 'neutral',
  Info: 'info',
  Success: 'success',
  Warning: 'warning',
  Error: 'error',
  Brand: 'brand',
});
const size = instance.getEnum('Size', {
  Medium: 'medium',
  Small: 'small',
});
const showIcon = instance.getBoolean('Show Icon');

// Defaults (status neutral, size medium, no icon) are left out to keep the snippet short.
const statusProp =
  status && status !== 'neutral'
    ? ` Status="BadgeStatus.${status[0].toUpperCase() + status.slice(1)}"`
    : '';
const sizeProp = size === 'small' ? ' Size="BadgeSize.Small"' : '';
const iconProp = showIcon ? ' ShowIcon' : '';

export default {
  example: figma.code`<Badge${statusProp}${sizeProp}${iconProp}>${label}</Badge>`,
  imports: ['@using Ckw.Elements.Blazor', '@using Ckw.Elements.Blazor.Icons'],
  id: 'badge',
  metadata: {
    nestable: true,
  },
};
