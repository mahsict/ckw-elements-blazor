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
