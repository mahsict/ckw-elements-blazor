namespace Ckw.Elements.Blazor.Icons;

/// <summary>Canonical icon identity and its original Figma component reference.</summary>
/// <param name="Name">Kebab-case source name.</param>
/// <param name="ComponentName">Generated Razor component name.</param>
/// <param name="FigmaNodeId">Original Figma node identifier.</param>
public sealed record IconMetadata(string Name, string ComponentName, string FigmaNodeId);
