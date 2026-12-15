// url=https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements?node-id=1510-449
// source=src/Ckw.Elements.Blazor/Components/Select.razor
// component=Select
/// <reference types="@figma/code-connect/figma-types" />
import figma from 'figma';

const instance = figma.selectedInstance;

const label = instance.getString('Label');
const filled = instance.getEnum('Filled', { True: true });
const item = filled ? instance.getString('Item') : '';
const placeholder = instance.getString('Placeholder');
const optional = instance.getBoolean('Show Optional');
const showInfo = instance.getBoolean('Show Info');
const description = instance.getBoolean('Show Description')
  ? instance.getString('Description')
  : '';
const isError = instance.getEnum('State', { Error: true });
const disabled = instance.getEnum('State', { Disabled: true });
const errorText =
  isError && instance.getBoolean('Show Error') ? instance.getString('Error Text') : '';
const value = item ? item.toLowerCase().replace(/[^a-z0-9]+/g, '-') : '';

export default {
  example: figma.code`<Select
  Label="${label}"
  Options="options"${value ? `\n  DefaultValue="${value}"` : ''}${
    placeholder && placeholder !== 'Bitte wählen' ? `\n  Placeholder="${placeholder}"` : ''
  }${
    errorText ? `\n  ErrorText="${errorText}"` : ''
  }${optional ? '\n  Optional' : ''}${showInfo ? '\n  ShowInfo' : ''}${disabled ? '\n  Disabled' : ''}
>${description ? `<Description>${description}</Description>` : ''}</Select>
@code {
  private readonly SelectOption[] options = [new("${value || 'option'}", ${JSON.stringify(item || 'Option')})];
}`,
  imports: ['@using Ckw.Elements.Blazor', '@using Ckw.Elements.Blazor.Icons'],
  id: 'select',
  metadata: {
    nestable: true,
  },
};
