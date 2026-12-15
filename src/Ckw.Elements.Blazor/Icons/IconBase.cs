using Microsoft.AspNetCore.Components;

namespace Ckw.Elements.Blazor.Icons;

/// <summary>Shared SVG icon properties.</summary>
public abstract class IconBase : CkwComponent
{
  /// <summary>Accessible title; omit for decorative icons.</summary>
  [Parameter] public string? Title { get; set; }
  /// <summary>CSS width and height, defaulting to 24 pixels.</summary>
  [Parameter] public string Size { get; set; } = "24";
}
