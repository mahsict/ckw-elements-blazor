namespace Ckw.Elements.Blazor;

/// <summary>Button visual emphasis.</summary>
public enum ButtonVariant
{
  /// <summary>Main action with a filled background.</summary>
  Primary,
  /// <summary>Supporting action with an outlined surface.</summary>
  Secondary,
  /// <summary>Low-emphasis action.</summary>
  Tertiary,
}
/// <summary>Button size.</summary>
public enum ButtonSize
{
  /// <summary>Large control and label tokens.</summary>
  Large,
  /// <summary>Medium control and label tokens.</summary>
  Medium,
  /// <summary>Compact control and label tokens.</summary>
  Small,
}
/// <summary>Badge semantic status.</summary>
public enum BadgeStatus
{
  /// <summary>Neutral attribute without a default icon.</summary>
  Neutral,
  /// <summary>Informational status.</summary>
  Info,
  /// <summary>Successful outcome.</summary>
  Success,
  /// <summary>Attention required.</summary>
  Warning,
  /// <summary>Error or failed outcome.</summary>
  Error,
  /// <summary>Filled brand highlight without a default icon.</summary>
  Brand,
}
/// <summary>Badge size.</summary>
public enum BadgeSize
{
  /// <summary>Default badge sizing.</summary>
  Medium,
  /// <summary>Compact badge sizing.</summary>
  Small,
}
/// <summary>Message semantic status.</summary>
public enum InlineMessageStatus
{
  /// <summary>Informational message.</summary>
  Info,
  /// <summary>Confirmation message.</summary>
  Success,
  /// <summary>Warning message.</summary>
  Warning,
  /// <summary>Error message.</summary>
  Error,
}
/// <summary>Message responsive layout.</summary>
public enum InlineMessageBreakpoint
{
  /// <summary>Follow the viewport breakpoint.</summary>
  Auto,
  /// <summary>Force the wide layout.</summary>
  Desktop,
  /// <summary>Force the compact layout.</summary>
  Mobile,
}
/// <summary>Card inner padding.</summary>
public enum CardPadding
{
  /// <summary>Default compact card padding.</summary>
  Medium,
  /// <summary>Roomier content card padding.</summary>
  Large,
}
/// <summary>Accessible card title element.</summary>
public enum CardTitleElement
{
  /// <summary>Level-two heading.</summary>
  H2,
  /// <summary>Level-three heading, the default.</summary>
  H3,
  /// <summary>Level-four heading.</summary>
  H4,
  /// <summary>Level-five heading.</summary>
  H5,
  /// <summary>Level-six heading.</summary>
  H6,
  /// <summary>Paragraph without heading semantics.</summary>
  P,
  /// <summary>Generic block without heading semantics.</summary>
  Div,
}
/// <summary>Definition list arrangement.</summary>
public enum KeyValueListLayout
{
  /// <summary>Label and value share a row.</summary>
  Inline,
  /// <summary>Value is below its label.</summary>
  Stacked,
}
/// <summary>Link presentation.</summary>
public enum TextLinkVariant
{
  /// <summary>Independent navigation action.</summary>
  Standalone,
  /// <summary>Underlined link within running text.</summary>
  Inline,
}
/// <summary>Standalone link size.</summary>
public enum TextLinkSize
{
  /// <summary>Large label tokens.</summary>
  Large,
  /// <summary>Medium label tokens.</summary>
  Medium,
  /// <summary>Small label tokens.</summary>
  Small,
}
/// <summary>Spinner presentation.</summary>
public enum LoadingSpinnerVariant
{
  /// <summary>Official orbiting-dot artwork.</summary>
  Brand,
  /// <summary>Single rotating current-color line.</summary>
  Inline,
}
/// <summary>Segment label and icon presentation.</summary>
public enum SegmentedControlContentMode
{
  /// <summary>Visible labels only.</summary>
  Label,
  /// <summary>Icons and labels on every segment.</summary>
  IconLabel,
  /// <summary>Icons throughout; only the selected segment reveals its label.</summary>
  IconCompact,
}
