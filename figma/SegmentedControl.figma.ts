// url=https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements?node-id=931-29325
// source=src/Ckw.Elements.Blazor/Components/SegmentedControl.razor
// component=SegmentedControl
/// <reference types="@figma/code-connect/figma-types" />
import figma from 'figma';

const instance = figma.selectedInstance;

// Platform=iOS holds the native Apple control (nested instance "Segmented Control" with
// "Option" instances); Web and Android hold CKW "Segment" instances. Match exact names so
// the nested Apple control is never mistaken for a segment.
const isApple = instance.getEnum('Platform', { iOS: true });

const segments = instance
  .findLayers((node) => node.type === 'INSTANCE' && node.name === (isApple ? 'Option' : 'Segment'))
  .filter((node) => node.type === 'INSTANCE');

let activeValue = '';
const usedValues = new Set<string>();
const items = segments.map((segment, index) => {
  const label = isApple ? segment.getString('Title') : segment.getString('Label');
  // Keep generated values safe for Razor attributes.
  const slug = (label || '')
    .toLowerCase()
    .replace(/[^a-z0-9\u00c0-\u024f]+/g, '-')
    .replace(/^-+|-+$/g, '');
  const base = slug || `segment-${index + 1}`;
  // The default instance has several segments with the same label ("Label"):
  // keep values unique so the pasted code has one radio per value.
  let value = base;
  for (let n = index + 1; usedValues.has(value); n += 1) value = `${base}-${n}`;
  usedValues.add(value);
  const active = isApple
    ? segment.getEnum('Is Selected', { True: true })
    : segment.getEnum('State', { Active: true });
  if (active) activeValue = value;
  return `new Segment("${value}", ${JSON.stringify(label || value)})`;
});

export default {
  example: figma.code`<SegmentedControl Label="Ansicht" Segments="segments"${activeValue ? ` DefaultValue="${activeValue}"` : ''} />
@code {
  private readonly Segment[] segments = [${items.join(', ')}];
}`,
  imports: ['@using Ckw.Elements.Blazor', '@using Ckw.Elements.Blazor.Icons'],
  id: 'segmented-control',
  metadata: {
    nestable: true,
  },
};
