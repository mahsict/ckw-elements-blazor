# Prototyping with CKW Elements

Start with an Interactive Server page. Copy the demo file from the local Explorer
and keep the examples you need. Playground changes are not written to the file.
Keep state in the component instance. Use `@bind-Value` and `EditForm` with
validation for model-owned fields. `DefaultValue` initializes an unbound field.
Use `Button` for actions, `TextLink` for navigation, `InlineMessage` for context
and `Badge` for short statuses. Use icons from `/icons`, tokens from `/foundations`
and the guidelines in `/DESIGN.md`. Never depend on color alone.

Test mobile and desktop layouts, Tab order and screen-reader names. Do not
copy proprietary fonts or logos into consumer applications.
