// url=https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements?node-id=2391-3683
// source=src/Ckw.Elements.Blazor/Components/CheckboxGroup.razor
// component=CheckboxGroup
/// <reference types="@figma/code-connect/figma-types" />
import figma from 'figma';

const instance = figma.selectedInstance;

const label = instance.getString('Label');
const optional = instance.getBoolean('Show Optional');
const showInfo = instance.getBoolean('Show Info');
const description = instance.getBoolean('Show Description')
  ? instance.getString('Description')
  : '';
const errorText = instance.getEnum('State', { Error: true })
  ? instance.getString('Error Text')
  : '';
const disabled = instance.getEnum('State', { Disabled: true });

// The options are the nested Checkbox instances ("Option 1", "Option 2", …).
const options = instance
  .findLayers((layer) => layer.type === 'INSTANCE' && layer.name.startsWith('Option'))
  .filter((layer) => layer.type === 'INSTANCE');
const children = options
  .map((option) => {
    const checked = option.getEnum('Checked', {
      False: '',
      True: ' DefaultValue="true"',
      Indeterminate: ' DefaultValue="@((bool?)null)"',
    });
    const optionDescription = option.getBoolean('Show Description')
      ? option.getString('Description')
      : '';
    const optionError =
      option.getEnum('State', { Error: true }) && option.getBoolean('Show Error')
        ? option.getString('Error Text')
        : '';
    const optionDisabled = option.getEnum('State', { Disabled: true });
    return `\n  <Checkbox Label="${option.getString('Label')}"${checked ?? ''}${optionError ? ` ErrorText="${optionError}"` : ''}${optionDisabled ? ' Disabled' : ''}>${optionDescription ? `<Description>${optionDescription}</Description>` : ''}</Checkbox>`;
  })
  .join('');

export default {
  example: figma.code`<CheckboxGroup Label="${label}"${errorText ? ` ErrorText="${errorText}"` : ''}${optional ? ' Optional' : ''}${
    showInfo ? ' ShowInfo' : ''
  }${disabled ? ' Disabled' : ''}>${description ? `<Description>${description}</Description>` : ''}<ChildContent>${children}</ChildContent>
</CheckboxGroup>`,
  imports: ['@using Ckw.Elements.Blazor', '@using Ckw.Elements.Blazor.Icons'],
  id: 'checkbox-group',
  metadata: {
    nestable: true,
  },
};
