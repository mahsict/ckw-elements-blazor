// url=https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements?node-id=2390-329
// source=src/Ckw.Elements.Blazor/Components/Card.razor
// component=Card
/// <reference types="@figma/code-connect/figma-types" />
import figma from 'figma';

const instance = figma.selectedInstance;

// Interactive=True is a whole-card link; State (Hover/Focus) is interaction state only.
const interactive = instance.getEnum('Interactive', { True: true });
const padding = instance.getEnum('Padding', {
  Medium: 'medium',
  Large: 'large',
});
const showHeader = instance.getBoolean('Show Header');
const title = instance.getString('Title');
const description = instance.getBoolean('Show Description')
  ? instance.getString('Description')
  : '';
const showChevron = interactive ? instance.getBoolean('Show Chevron') : true;
const content = instance.getSlot('Content');
// The icon is swapped to a connected CKW icon, which renders its own snippet (e.g. <IconBarGraph />).
const iconLayer =
  showHeader && instance.getBoolean('Show Icon') ? instance.getInstanceSwap('Icon') : undefined;
const icon = iconLayer && iconLayer.type === 'INSTANCE' ? iconLayer.executeTemplate().example : '';

// Defaults (static, padding medium, chevron on, no icon) are left out to keep the snippet short.
const hrefProp = interactive ? ' Href="/"' : '';
const paddingProp = padding === 'large' ? ' Padding="CardPadding.Large"' : '';
const chevronProp = showChevron ? '' : ' ShowChevron="false"';
const headerOpen = showHeader ? `\n  <CardHeader>${icon ? '<Icon>' : ''}` : '';
const headerRest = showHeader
  ? `${icon ? '</Icon>' : ''}<ChildContent>
    <CardTitle>${title}</CardTitle>${description ? `\n    <CardDescription>${description}</CardDescription>` : ''}
  </ChildContent></CardHeader>`
  : '';

export default {
  example: figma.code`<Card${hrefProp}${paddingProp}${chevronProp}>${headerOpen}${icon}${headerRest}
  <CardContent>
    ${content}
  </CardContent>
</Card>`,
  imports: ['@using Ckw.Elements.Blazor', '@using Ckw.Elements.Blazor.Icons'],
  id: 'card',
  metadata: {
    nestable: true,
  },
};
