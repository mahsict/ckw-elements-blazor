// url=https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements?node-id=2391-3578
// source=src/Ckw.Elements.Blazor/Components/RadioGroup.razor
// component=RadioGroup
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

// The options are the nested Radio instances ("Option 1", "Option 2", …).
const toValue = (text: string) => text.toLowerCase().replace(/[^a-z0-9äöü]+/g, '-');
const radios = instance
  .findLayers((layer) => layer.type === 'INSTANCE' && layer.name.startsWith('Option'))
  .filter((layer) => layer.type === 'INSTANCE');
let selected = '';
const options = radios
  .map((radio, index) => {
    const text = radio.getString('Label');
    const radioDescription = radio.getBoolean('Show Description')
      ? radio.getString('Description')
      : '';
    const radioDisabled = radio.getEnum('State', { Disabled: true });
    const key = `${toValue(text)}-${index + 1}`;
    if (radio.getEnum('Checked', { True: true })) selected = key;
    return `\n    new RadioGroupOption("${key}", ${JSON.stringify(text)}${radioDisabled ? ', Disabled: true' : ''}${radioDescription ? `, Description: @<text>${radioDescription}</text>` : ''}),`;
  })
  .join('');

export default {
  example: figma.code`<RadioGroup
  Label="${label}"
  Options="options"${selected ? `\n  DefaultValue="${selected}"` : ''}${errorText ? `\n  ErrorText="${errorText}"` : ''}${optional ? '\n  Optional' : ''}${
    showInfo ? '\n  ShowInfo' : ''
  }${disabled ? '\n  Disabled' : ''}
>${description ? `<Description>${description}</Description>` : ''}</RadioGroup>
@code {
  private readonly RadioGroupOption[] options = [${options}
  ];
}`,
  imports: ['@using Ckw.Elements.Blazor', '@using Ckw.Elements.Blazor.Icons'],
  id: 'radio-group',
  metadata: {
    nestable: true,
  },
};
