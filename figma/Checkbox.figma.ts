// url=https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements?node-id=2391-3196
// source=src/Ckw.Elements.Blazor/Components/Checkbox.razor
// component=Checkbox
/// <reference types="@figma/code-connect/figma-types" />
import figma from 'figma';

const instance = figma.selectedInstance;

const label = instance.getString('Label');
const checked = instance.getEnum('Checked', {
  False: '',
  True: ' DefaultValue="true"',
  Indeterminate: ' DefaultValue="@((bool?)null)"',
});
const description = instance.getBoolean('Show Description')
  ? instance.getString('Description')
  : '';
const isError = instance.getEnum('State', { Error: true });
const disabled = instance.getEnum('State', { Disabled: true });
const errorText =
  isError && instance.getBoolean('Show Error') ? instance.getString('Error Text') : '';

// Defaults (unchecked, enabled, no help or error text) are left out to keep the snippet short.
export default {
  example: figma.code`<Checkbox Label="${label}"${checked ?? ''}${errorText ? ` ErrorText="${errorText}"` : ''}${disabled ? ' Disabled' : ''}>${description ? `<Description>${description}</Description>` : ''}</Checkbox>`,
  imports: ['@using Ckw.Elements.Blazor', '@using Ckw.Elements.Blazor.Icons'],
  id: 'checkbox',
  metadata: {
    nestable: true,
  },
};
