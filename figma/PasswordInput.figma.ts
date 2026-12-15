// url=https://www.figma.com/design/wGx1Y74QZIsy40UATyN6bI/CKW-Elements?node-id=2338-182
// source=src/Ckw.Elements.Blazor/Components/PasswordInput.razor
// component=PasswordInput
/// <reference types="@figma/code-connect/figma-types" />
import figma from 'figma';

const instance = figma.selectedInstance;

// Visibility is runtime state in code; a visible password in Figma maps to defaultVisible.
const visible = instance.getEnum('Visible', { True: true });
const field = instance.findInstance('Input Field');
const hasField = field.type === 'INSTANCE';

const label = hasField ? field.getString('Label') : 'Passwort';
const placeholder = hasField ? field.getString('Placeholder') : '';
const description =
  hasField && field.getBoolean('Show Description') ? field.getString('Description') : '';
const optional = hasField && field.getBoolean('Show Optional');
const showInfo = hasField && field.getBoolean('Show Info');
const isError = hasField && field.getEnum('State', { Error: true });
// Toggle=Disabled is the disabled Password Input; hover/focus of the toggle are interaction states only.
const disabled =
  instance.getEnum('Toggle', { Disabled: true }) ||
  (hasField && field.getEnum('State', { Disabled: true }));
const errorText =
  isError && hasField && field.getBoolean('Show Error') ? field.getString('Error Text') : '';

export default {
  example: figma.code`<PasswordInput Label="${label}"${
    placeholder ? ` Placeholder="${placeholder}"` : ''
  }${optional ? ' Optional' : ''}${showInfo ? ' ShowInfo' : ''}${
    errorText ? ` ErrorText="${errorText}"` : ''
  }${disabled ? ' Disabled' : ''}${visible ? ' DefaultVisible' : ''}>${description ? `<Description>${description}</Description>` : ''}</PasswordInput>`,
  imports: ['@using Ckw.Elements.Blazor', '@using Ckw.Elements.Blazor.Icons'],
  id: 'password-input',
  metadata: {
    nestable: true,
  },
};
