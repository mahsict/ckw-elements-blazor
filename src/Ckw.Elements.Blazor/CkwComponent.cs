using Microsoft.AspNetCore.Components;

namespace Ckw.Elements.Blazor;

/// <summary>Shared root attributes and element access for CKW components.</summary>
public abstract class CkwComponent : ComponentBase
{
  /// <summary>Additional root CSS classes.</summary>
  [Parameter] public string? Class { get; set; }
  /// <summary>Additional native and accessibility attributes.</summary>
  [Parameter(CaptureUnmatchedValues = true)]
  public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }
  /// <summary>The rendered native element, available after interactive rendering.</summary>
  public ElementReference Element { get; protected set; }
  /// <summary>Moves keyboard focus to the native element.</summary>
  public ValueTask FocusAsync() => Element.FocusAsync();
  /// <summary>Combines component and consumer classes.</summary>
  protected string Classes(params string?[] classes) =>
      string.Join(" ", classes.Append(Class).Append(Attribute("class")).Where(x => !string.IsNullOrWhiteSpace(x)));
  /// <summary>Reads a native attribute supplied by the consumer.</summary>
  protected string? Attribute(string name) =>
      AdditionalAttributes?.TryGetValue(name, out var value) == true ? value?.ToString() : null;
  /// <summary>Converts a typed variant to its CSS suffix.</summary>
  protected static string Css<T>(T value) where T : Enum =>
      System.Text.RegularExpressions.Regex.Replace(value.ToString(), "([a-z])([A-Z])", "$1-$2").ToLowerInvariant();
  /// <summary>Secures links opening a new browsing context.</summary>
  protected static string? LinkRel(string? target, string? rel) =>
      target == "_blank" ? string.Join(" ", new[] { rel, "noopener", "noreferrer" }.Where(x => !string.IsNullOrWhiteSpace(x))) : rel;
}
