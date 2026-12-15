using Ckw.Elements.Blazor;
using Ckw.Elements.Explorer.Components.Examples;

namespace Ckw.Elements.Explorer.Components;

internal sealed record ExampleCatalog(Type Demo, string Description, params Type[] Components)
{
  public string Name => Components[0].Name;

  public static readonly ExampleCatalog[] All =
  [
    new(typeof(BadgeExamples), "Status und Kennzeichnung", typeof(Badge)),
    new(typeof(ButtonExamples), "Aktionen und Navigation", typeof(Button)),
    new(typeof(CardExamples), "Inhalte und Aktionen gruppieren", typeof(Card), typeof(CardHeader), typeof(CardTitle), typeof(CardDescription), typeof(CardContent), typeof(CardFooter)),
    new(typeof(CheckboxExamples), "Mehrfachauswahl und Gruppen", typeof(Checkbox), typeof(CheckboxGroup)),
    new(typeof(InlineMessageExamples), "Kontextbezogene Rückmeldungen", typeof(InlineMessage)),
    new(typeof(InputFieldExamples), "Texte, Zahlen und Einheiten", typeof(InputField)),
    new(typeof(KeyValueListExamples), "Merkmale und Summen", typeof(KeyValueList), typeof(KeyValueItem)),
    new(typeof(LoadingSpinnerExamples), "Laufende Vorgänge", typeof(LoadingSpinner)),
    new(typeof(PasswordInputExamples), "Passwort mit Sichtbarkeitsschalter", typeof(PasswordInput)),
    new(typeof(RadioGroupExamples), "Einzelauswahl mit Optionen", typeof(RadioGroup)),
    new(typeof(SegmentedControlExamples), "Ansicht umschalten", typeof(SegmentedControl)),
    new(typeof(SelectExamples), "Auswahlliste mit Tastatursuche", typeof(Select)),
    new(typeof(TextLinkExamples), "Links im Text und im Router", typeof(TextLink)),
  ];

  public string ReadSource()
  {
    using var stream = Demo.Assembly.GetManifestResourceStream($"Examples.{Demo.Name}.razor")
      ?? throw new InvalidOperationException($"Missing example source for {Name}.");
    using var reader = new StreamReader(stream);
    return reader.ReadToEnd();
  }
}
