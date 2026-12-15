using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;

namespace Ckw.Elements.Blazor.BrowserTests;

/// <summary>Real-browser checks of the explorer pages: accessibility and interactive behaviour.</summary>
[Collection(ExplorerCollection.Name)]
public sealed class ExplorerTests(ExplorerFixture fixture)
{
  // KNOWN_ISSUES.md "Token colour contrast below WCAG AA": excluded from color-contrast only.
  private static readonly string[] KnownContrastIssues =
  [
    ".ckw-badge--error",
    ".ckw-select__trigger[data-placeholder] > .ckw-select__value",
  ];

  [Theory]
  [InlineData("")]
  [InlineData("icons")]
  [InlineData("foundations")]
  [InlineData("usage")]
  public async Task PagesHaveNoAxeViolations(string path)
  {
    var page = await fixture.OpenAsync(path);
    await AssertNoAxeViolationsAsync(page);
    await page.CloseAsync();
  }

  [Theory]
  [InlineData("Badge", "basic statuses sizes icon all-variants")]
  [InlineData("Button", "basic variants sizes states loading icons as-link container all-variants")]
  [InlineData("Card", "static interactive icon padding composition")]
  [InlineData("Checkbox", "basic checked-states states with-description group select-all")]
  [InlineData("InlineMessage", "basic statuses title icon actions breakpoints all-variants")]
  [InlineData("InputField", "basic empty filled specials controlled all-variants")]
  [InlineData("KeyValueList", "inline stacked total all-variants")]
  [InlineData("LoadingSpinner", "default inline sizes on-dark")]
  [InlineData("PasswordInput", "basic empty filled controlled all-variants")]
  [InlineData("RadioGroup", "basic states with-description specials controlled")]
  [InlineData("SegmentedControl", "basic width icons controlled states all-variants")]
  [InlineData("Select", "basic states specials controlled open")]
  [InlineData("TextLink", "basic variants sizes states icons in-text as-child all-variants")]
  public async Task ExamplesIncludeInteractivePlaygroundAndAccessibleVariants(string component, string examples)
  {
    var page = await fixture.OpenAsync($"components/{component}");
    try
    {
      await Assertions.Expect(page.Locator("#playground .controls")).ToBeVisibleAsync();
      await Assertions.Expect(page.Locator("#source code")).ToContainTextAsync($"<{component}");
      foreach (var id in examples.Split(' ').Prepend("playground"))
      {
        await Assertions.Expect(page.Locator($"#{id} :is([class*='ckw-'],svg)").First).ToBeVisibleAsync();
      }
      await page.EvaluateAsync("document.fonts.ready");
      await AssertNoAxeViolationsAsync(page);
      await page.SetViewportSizeAsync(390, 844);
      Assert.True(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth <= innerWidth"),
        $"Horizontal overflow on {component} at 390px");
    }
    finally { await page.CloseAsync(); }
  }

  [Fact]
  public async Task ClosedSelectSearchSurvivesTheServerRoundTrip()
  {
    var page = await fixture.OpenAsync();
    await page.Locator("#country").PressAsync("d");
    await Assertions.Expect(page.GetByRole(AriaRole.Option, new() { Name = "Deutschland" })).ToBeFocusedAsync();
    await page.Keyboard.PressAsync("Enter");
    await Assertions.Expect(page.Locator("#country")).ToContainTextAsync("Deutschland");
    await page.CloseAsync();
  }

  [Fact]
  public async Task PlaygroundStateIsIsolatedBetweenCircuitsAndResetsOnNavigation()
  {
    var first = await fixture.OpenAsync("components/Button");
    var second = await fixture.OpenAsync("components/Button");
    await first.Locator("#playground .ckw-button").ClickAsync();
    await Assertions.Expect(first.Locator("#playground [role=status]")).ToHaveTextAsync("Klicks: 1");
    await Assertions.Expect(second.Locator("#playground [role=status]")).ToHaveTextAsync("Klicks: 0");
    await first.Locator("main a").First.ClickAsync();
    await first.Locator(".catalog-grid a[href='components/Select']").ClickAsync();
    await first.Locator("#playground [role=combobox]").ClickAsync();
    await Assertions.Expect(first.GetByRole(AriaRole.Listbox)).ToBeVisibleAsync();
    await first.Keyboard.PressAsync("Escape");
    await first.Locator("main a").First.ClickAsync();
    await first.Locator(".catalog-grid a[href='components/Button']").ClickAsync();
    await Assertions.Expect(first.Locator("#playground [role=status]")).ToHaveTextAsync("Klicks: 0");
    await first.CloseAsync();
    await second.CloseAsync();
  }

  [Fact]
  public async Task DocumentationIsShippedWithTheExplorer()
  {
    using var client = new HttpClient { BaseAddress = fixture.BaseAddress };
    foreach (var path in new[] { "DESIGN.md", "llms.txt", "llms-full.txt", "ckw-components.md", "ckw-prototyping.md" })
    {
      var response = await client.GetAsync(path);
      Assert.True(response.IsSuccessStatusCode, path);
      Assert.Contains("CKW", await response.Content.ReadAsStringAsync());
    }
  }

  [Theory]
  [InlineData(390, 106)]
  [InlineData(1280, 114)]
  public async Task ComponentGeometryMatchesReferenceAtBothBreakpoints(int width, int messageHeight)
  {
    var page = await fixture.OpenAsync();
    await page.SetViewportSizeAsync(width, 900);
    await page.EvaluateAsync("document.fonts.ready");
    // Reference measurements from the original components at the same container widths.
    var buttons = await page.Locator("#buttons button:not(:disabled):not([aria-busy])")
      .EvaluateAllAsync<string[]>("items => items.map(el => `${el.offsetHeight}/${getComputedStyle(el).fontSize}`)");
    Assert.Equal(Enumerable.Repeat(new[] { "48/18px", "48/16px", "40/16px" }, 3).SelectMany(row => row), buttons);
    var heights = await page.EvaluateAsync<int[]>("""
        () => {
          const message = document.querySelector('.ckw-inline-message');
          message.style.width = `${Math.min(640, innerWidth) - 20}px`;
          return ['.ckw-badge--medium', '.ckw-badge--small', '.ckw-card--interactive',
            '.ckw-checkbox', '.ckw-inline-message', '.ckw-key-value-list', '.ckw-password-input',
            '.ckw-choice-group[role=radiogroup]', '.ckw-segmented-control', '.ckw-select']
            .map(selector => document.querySelector(selector).offsetHeight);
        }
        """);
    Assert.Equal(new[] { 22, 20, 56, 24, messageHeight, 77, 70, 122, 40, 70 }, heights);
    await page.CloseAsync();
  }

  [Fact]
  public async Task ReconnectedCircuitRetainsStateAndHandlesOneClickOnce()
  {
    var page = await fixture.Browser.NewPageAsync();
    var connected = new TaskCompletionSource<IWebSocketRoute>();
    var reconnected = new TaskCompletionSource<bool>();
    await page.RouteWebSocketAsync(url => new Uri(url).AbsolutePath == "/_blazor", socket =>
    {
      socket.ConnectToServer();
      if (!connected.TrySetResult(socket)) reconnected.TrySetResult(true);
    });
    await page.GotoAsync(fixture.BaseAddress.ToString());
    await page.Locator(".explorer[data-interactive=true]").WaitForAsync();
    var button = page.Locator("#buttons button").First;
    await button.ClickAsync();
    await Assertions.Expect(page.Locator("#click-count")).ToHaveTextAsync("Klicks: 1");
    var signalR = await connected.Task.WaitAsync(TimeSpan.FromSeconds(10));
    await signalR.CloseAsync(new() { Code = 1012, Reason = "Test reconnect" });
    await reconnected.Task.WaitAsync(TimeSpan.FromSeconds(20));
    await Assertions.Expect(page.Locator("#components-reconnect-modal")).ToBeHiddenAsync();
    await button.ClickAsync();
    await Assertions.Expect(page.Locator("#click-count")).ToHaveTextAsync("Klicks: 2");
    await page.CloseAsync();
  }

  [Fact]
  public async Task PrerenderNeedsNoJavaScriptAndModuleFailureIsVisible()
  {
    using var http = new HttpClient();
    var html = await http.GetStringAsync(fixture.BaseAddress);
    Assert.Contains("data-interactive=\"false\"", html);
    Assert.Contains("ckw-select__trigger", html);
    var page = await fixture.Browser.NewPageAsync();
    await page.RouteAsync("**/js/fields*.js*", route => route.AbortAsync());
    await page.GotoAsync(fixture.BaseAddress.ToString());
    await Assertions.Expect(page.GetByRole(AriaRole.Alert)).ToContainTextAsync("nicht geladen");
    await page.CloseAsync();
  }

  [Fact]
  public async Task SelectOpensChoosesAndClosesWithKeyboard()
  {
    var page = await fixture.OpenAsync();
    var trigger = page.GetByRole(AriaRole.Combobox, new() { Name = "Land" });
    await trigger.FocusAsync();
    await page.Keyboard.PressAsync("ArrowDown");

    var listbox = page.GetByRole(AriaRole.Listbox, new() { Name = "Land" });
    await Assertions.Expect(listbox).ToBeVisibleAsync();
    await Assertions.Expect(trigger).ToHaveAttributeAsync("aria-expanded", "true");
    await AssertNoAxeViolationsAsync(page);

    await page.Keyboard.PressAsync("ArrowDown");
    await page.Keyboard.PressAsync("Enter");

    await Assertions.Expect(listbox).ToBeHiddenAsync();
    await Assertions.Expect(trigger).ToHaveAttributeAsync("aria-expanded", "false");
    await Assertions.Expect(trigger).ToBeFocusedAsync();
    await Assertions.Expect(trigger).ToContainTextAsync("Deutschland");
    await page.CloseAsync();
  }

  [Fact]
  public async Task SelectClosesOnEscapeWithoutChanging()
  {
    var page = await fixture.OpenAsync();
    var trigger = page.GetByRole(AriaRole.Combobox, new() { Name = "Land" });
    await trigger.ClickAsync();
    var listbox = page.GetByRole(AriaRole.Listbox, new() { Name = "Land" });
    await Assertions.Expect(listbox).ToBeVisibleAsync();

    await page.Keyboard.PressAsync("ArrowDown");
    await page.Keyboard.PressAsync("Escape");

    await Assertions.Expect(listbox).ToBeHiddenAsync();
    await Assertions.Expect(trigger).ToBeFocusedAsync();
    await Assertions.Expect(trigger).ToHaveAttributeAsync("data-placeholder", "");
    await page.CloseAsync();
  }

  [Fact]
  public async Task SegmentedControlMovesSelectionWithArrowKeys()
  {
    var page = await fixture.OpenAsync();
    var group = page.GetByRole(AriaRole.Radiogroup, new() { Name = "Zeitraum" });
    var month = group.GetByRole(AriaRole.Radio, new() { Name = "Monat" });
    var year = group.GetByRole(AriaRole.Radio, new() { Name = "Jahr" });
    await Assertions.Expect(month).ToBeCheckedAsync();
    await Assertions.Expect(group.Locator(".ckw-segmented-control__indicator")).ToBeVisibleAsync();

    await month.FocusAsync();
    await page.Keyboard.PressAsync("ArrowRight");

    await Assertions.Expect(year).ToBeCheckedAsync();
    await Assertions.Expect(year).ToBeFocusedAsync();
    await Assertions.Expect(year).ToHaveAttributeAsync("tabindex", "0");
    await Assertions.Expect(month).ToHaveAttributeAsync("tabindex", "-1");

    await page.Keyboard.PressAsync("Home");
    await Assertions.Expect(month).ToBeCheckedAsync();
    await page.CloseAsync();
  }

  [Fact]
  public async Task PasswordToggleRevealsValueAndKeepsFocusInInput()
  {
    var page = await fixture.OpenAsync();
    var input = page.Locator("#password");
    await input.FillAsync("geheim");
    var toggle = page.GetByRole(AriaRole.Button, new() { Name = "Passwort anzeigen" });

    await Assertions.Expect(input).ToHaveAttributeAsync("type", "password");
    await toggle.ClickAsync();
    await Assertions.Expect(input).ToHaveAttributeAsync("type", "text");
    await Assertions.Expect(toggle).ToHaveAttributeAsync("aria-pressed", "true");
    await Assertions.Expect(input).ToBeFocusedAsync();
    await Assertions.Expect(input).ToHaveValueAsync("geheim");
    await page.CloseAsync();
  }

  [Fact]
  public async Task ButtonClicksReachTheServerCircuit()
  {
    var page = await fixture.OpenAsync();
    await page.GetByRole(AriaRole.Button, new() { Name = "Primary / Large" }).ClickAsync();
    await Assertions.Expect(page.Locator("#click-count")).ToHaveTextAsync("Klicks: 1");
    await page.CloseAsync();
  }

  [Fact]
  public async Task InvalidSelectFocusesTriggerAndValidFormSubmits()
  {
    var page = await fixture.OpenAsync();
    var submit = page.GetByRole(AriaRole.Button, new() { Name = "Formular speichern" });
    var trigger = page.GetByRole(AriaRole.Combobox, new() { Name = "Land" });
    await page.Locator("#name").FillAsync("Anna");

    await submit.ClickAsync();
    await Assertions.Expect(trigger).ToBeFocusedAsync();
    await Assertions.Expect(page.Locator("#submit-result")).ToBeEmptyAsync();

    await trigger.ClickAsync();
    await page.GetByRole(AriaRole.Option, new() { Name = "Schweiz" }).ClickAsync();
    await submit.ClickAsync();

    await Assertions.Expect(page.Locator("#submit-result")).ToHaveTextAsync("Gespeichert: Anna / ch");
    await page.CloseAsync();
  }

  private static async Task AssertNoAxeViolationsAsync(IPage page)
  {
    var withoutContrast = await page.RunAxe(new AxeRunOptions
    {
      Rules = new Dictionary<string, RuleOptions> { ["color-contrast"] = new() { Enabled = false } },
    });
    var contrastContext = new AxeRunContext
    {
      Include = [new AxeSelector("html")],
      Exclude = [.. KnownContrastIssues.Select(selector => new AxeSelector(selector))],
    };
    var contrast = await page.RunAxe(contrastContext, new AxeRunOptions
    {
      RunOnly = new RunOnlyOptions { Type = "rule", Values = ["color-contrast"] },
    });

    var violations = withoutContrast.Violations.Concat(contrast.Violations)
      .Select(v => $"{v.Id} ({v.Impact}): {v.Help}\n  {string.Join("\n  ", v.Nodes.Select(n => n.Target.ToString()))}")
      .ToArray();
    Assert.True(violations.Length == 0, string.Join("\n\n", violations));
  }
}
