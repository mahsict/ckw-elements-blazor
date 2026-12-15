using Microsoft.AspNetCore.Components;

namespace Ckw.Elements.Blazor;

/// <summary>An option in a radio group.</summary>
public sealed record RadioGroupOption(string Value, string Label, bool Disabled = false, RenderFragment? Description = null, RenderFragment? LabelContent = null);
/// <summary>An option in a select.</summary>
public sealed record SelectOption(string Value, string Label, bool Disabled = false);
/// <summary>A segmented control choice.</summary>
public sealed record Segment(string Value, string? Label = null, RenderFragment? Icon = null, bool Disabled = false, string? AccessibleLabel = null);
