using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Ckw.Elements.Blazor;

/// <summary>Card title with a configurable semantic heading level.</summary>
public class CardTitle : CkwComponent
{
  /// <summary>Title content.</summary>
  [Parameter] public RenderFragment? ChildContent { get; set; }
  /// <summary>Native element; h3 by default.</summary>
  [Parameter] public CardTitleElement As { get; set; } = CardTitleElement.H3;
  /// <inheritdoc />
  protected override void BuildRenderTree(RenderTreeBuilder builder)
  {
    builder.OpenElement(0, Css(As));
    builder.AddMultipleAttributes(1, AdditionalAttributes);
    builder.AddAttribute(2, "class", Classes("ckw-card__title"));
    builder.AddElementReferenceCapture(3, element => Element = element);
    builder.AddContent(4, ChildContent);
    builder.CloseElement();
  }
}
