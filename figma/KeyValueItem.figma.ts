// url=https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements?node-id=2391-284
// source=src/Ckw.Elements.Blazor/Components/KeyValueItem.razor
// component=KeyValueItem
/// <reference types="@figma/code-connect/figma-types" />
import figma from 'figma';

const instance = figma.selectedInstance;

// Layout is set on the KeyValueList in code, so the item only maps label, value and total.
const label = instance.getString('Label');
const isBadge = instance.getEnum('Value Type', { Badge: true });
const total = instance.getEnum('Total', { True: true });
const badge = isBadge ? instance.findInstance('Badge') : null;
const value =
  badge && badge.type === 'INSTANCE'
    ? badge.executeTemplate().example
    : instance.getString('Value');

const totalProp = total ? ' Total' : '';

export default {
  example: figma.code`<KeyValueItem${totalProp}><Label>${label}</Label><ChildContent>${value}</ChildContent></KeyValueItem>`,
  imports: ['@using Ckw.Elements.Blazor', '@using Ckw.Elements.Blazor.Icons'],
  id: 'key-value-item',
  metadata: {
    nestable: true,
  },
};
