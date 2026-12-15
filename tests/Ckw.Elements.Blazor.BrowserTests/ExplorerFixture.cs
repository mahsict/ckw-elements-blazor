using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;

namespace Ckw.Elements.Blazor.BrowserTests;

/// <summary>
/// Hosts the explorer on a real Kestrel port and shares one headless Chromium for all browser tests.
/// Set <c>CKW_BROWSER_CHANNEL</c> (for example <c>chrome</c>) to use an installed browser instead of
/// the Playwright Chromium build.
/// </summary>
public sealed class ExplorerFixture : IAsyncLifetime
{
  private readonly WebApplicationFactory<global::Program> factory = new WebApplicationFactory<global::Program>()
    .WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
  private IPlaywright? playwright;

  /// <summary>Base address of the running explorer, ending with a slash.</summary>
  public Uri BaseAddress { get; private set; } = default!;

  /// <summary>Shared browser instance.</summary>
  public IBrowser Browser { get; private set; } = default!;

  /// <inheritdoc />
  public async Task InitializeAsync()
  {
    factory.UseKestrel(0);
    factory.StartServer();
    var address = factory.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses
      .First(a => a.StartsWith("http://", StringComparison.Ordinal));
    BaseAddress = new Uri(address.Replace("[::]", "127.0.0.1", StringComparison.Ordinal).TrimEnd('/') + "/");

    playwright = await Playwright.CreateAsync();
    var channel = Environment.GetEnvironmentVariable("CKW_BROWSER_CHANNEL");
    Browser = await playwright.Chromium.LaunchAsync(new() { Headless = true, Channel = string.IsNullOrEmpty(channel) ? null : channel });
  }

  /// <summary>Opens a page and waits until the interactive server circuit has rendered it.</summary>
  public async Task<IPage> OpenAsync(string path = "")
  {
    var page = await Browser.NewPageAsync(new() { BaseURL = BaseAddress.ToString(), Locale = "de-CH" });
    await page.GotoAsync(path);
    await page.Locator(".explorer[data-interactive=true]").WaitForAsync();
    return page;
  }

  /// <inheritdoc />
  public async Task DisposeAsync()
  {
    if (Browser is not null)
    {
      await Browser.DisposeAsync();
    }
    playwright?.Dispose();
    await factory.DisposeAsync();
  }
}

/// <summary>Shares <see cref="ExplorerFixture"/> across all browser test classes.</summary>
[CollectionDefinition(Name)]
public sealed class ExplorerCollection : ICollectionFixture<ExplorerFixture>
{
  /// <summary>Collection name.</summary>
  public const string Name = "Explorer";
}
