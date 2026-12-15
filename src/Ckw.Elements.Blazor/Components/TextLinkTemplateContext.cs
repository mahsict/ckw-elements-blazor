using Microsoft.AspNetCore.Components;

namespace Ckw.Elements.Blazor;

/// <summary>Attributes and accessible contents for a custom navigation link.</summary>
/// <param name="Attributes">Apply these to the link, including classes, destination, and safe relationships.</param>
/// <param name="ChildContent">Render this content inside the link to preserve icons and external-link hints.</param>
public sealed record TextLinkTemplateContext(
  IReadOnlyDictionary<string, object> Attributes,
  RenderFragment ChildContent);
