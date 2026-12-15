using Bunit;
using Ckw.Elements.Blazor.Icons;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Routing;

namespace Ckw.Elements.Blazor.Tests;

public class ComponentTests : BunitContext
{
  public ComponentTests()
  {
    JSInterop.Mode = JSRuntimeMode.Loose;
    JSInterop.SetupModule("./_content/Ckw.Elements.Blazor/js/fields.js");
  }

  [Fact]
  public void EveryIconAndAliasRendersAccessibleSvg()
  {
    foreach (var name in IconCatalog.Components.Keys.Concat(IconCatalog.Aliases.Keys))
    {
      var icon = Render<Icon>(p => p.Add(x => x.Name, name).Add(x => x.Title, name));
      Assert.Equal(name, icon.Find("svg").GetAttribute("aria-label"));
      Assert.Equal("img", icon.Find("svg").GetAttribute("role"));
      Assert.NotEmpty(icon.FindAll("svg path"));
    }
    var decorative = Render<Icon>(p => p.Add(x => x.Name, "information"));
    Assert.Equal("true", decorative.Find("svg").GetAttribute("aria-hidden"));
    Assert.Throws<ArgumentException>(() => Render<Icon>(p => p.Add(x => x.Name, "not-an-icon")));
  }

  [Fact]
  public void LoadingButtonIgnoresActivationButRemainsFocusable()
  {
    var clicks = 0;
    var button = Render<Button>(p => p.Add(x => x.Loading, true)
        .Add(x => x.OnClick, () => clicks++).AddChildContent("Speichern"));
    button.Find("button").Click();
    Assert.Equal(0, clicks);
    Assert.False(button.Find("button").HasAttribute("disabled"));
    Assert.Equal("true", button.Find("button").GetAttribute("aria-busy"));
    Assert.Equal("button", button.Find("button").GetAttribute("type"));
  }

  [Fact]
  public void DisabledLinkLosesNavigationAndExternalLinksStaySafe()
  {
    var button = Render<Button>(p => p.Add(x => x.Href, "/target").Add(x => x.Disabled, true));
    Assert.False(button.Find("a").HasAttribute("href"));
    Assert.Equal("-1", button.Find("a").GetAttribute("tabindex"));
    var link = Render<TextLink>(p => p.Add(x => x.Href, "https://example.com")
        .Add(x => x.External, true).Add(x => x.Rel, "nofollow").AddChildContent("External"));
    Assert.Contains("noopener", link.Find("a").GetAttribute("rel"));
    Assert.Contains("nofollow", link.Find("a").GetAttribute("rel"));
    Assert.Contains("neuem Tab", link.Find(".ckw-text-link__sr-only").TextContent);
  }

  [Fact]
  public void NavigationTemplateRetainsLinkSemanticsAndAccessibleContent()
  {
    var link = Render<TextLink>(p => p.Add(x => x.Href, "/invoices")
      .Add(x => x.External, true)
      .AddChildContent("Invoices")
      .Add(x => x.LinkTemplate, context => builder =>
      {
        builder.OpenComponent<NavLink>(0);
        builder.AddMultipleAttributes(1, context.Attributes);
        builder.AddAttribute(2, nameof(NavLink.ChildContent), context.ChildContent);
        builder.CloseComponent();
      }));
    Assert.Equal("/invoices", link.Find("a").GetAttribute("href"));
    Assert.Contains("ckw-text-link", link.Find("a").GetAttribute("class"));
    Assert.Contains("noopener", link.Find("a").GetAttribute("rel"));
    Assert.Contains("Invoices", link.Find("a").TextContent);
    Assert.Contains("neuem Tab", link.Find("a").TextContent);
  }

  [Fact]
  public void InputSupportsUnboundChangesAndParentOwnedRequests()
  {
    var input = Render<InputField>(p => p.Add(x => x.DefaultValue, "initial"));
    input.Find("input").Input("changed");
    Assert.Equal("changed", input.Find("input").GetAttribute("value"));
    string? requested = null;
    var controlled = Render<InputField>(p => p.Add(x => x.Value, "owned")
        .Add(x => x.ValueChanged, value => requested = value));
    controlled.Find("input").Input("request");
    Assert.Equal("request", requested);
    Assert.Equal("owned", controlled.Instance.Value);
  }

  [Fact]
  public void InputMergesDescriptionIdsAndDoesNotUsePlaceholderAsLabel()
  {
    var input = Render<InputField>(p => p.Add(x => x.Id, "name")
        .Add(x => x.Label, "Name").Add(x => x.Prefix, "CHF").Add(x => x.Suffix, "kWh")
        .Add(x => x.Description, builder => builder.AddContent(0, "Description"))
        .Add(x => x.ErrorText, "Invalid")
        .AddUnmatched("aria-describedby", "external"));
    Assert.Equal("name", input.Find("label").GetAttribute("for"));
    Assert.Equal("external name-description name-error name-prefix name-suffix",
        input.Find("input").GetAttribute("aria-describedby"));
    Assert.Equal("true", input.Find("input").GetAttribute("aria-invalid"));
    Assert.False(input.Find("input").HasAttribute("placeholder"));
  }

  [Fact]
  public async Task EditContextValidationUpdatesErrorAndFieldState()
  {
    var model = new Model();
    var context = new EditContext(model);
    var messages = new ValidationMessageStore(context);
    var form = Render<EditForm>(p => p.Add(x => x.EditContext, context)
        .Add(x => x.ChildContent, _ => builder =>
        {
          builder.OpenComponent<InputField>(0);
          builder.AddAttribute(1, nameof(InputField.Value), model.Name);
          builder.AddAttribute(2, nameof(InputField.ValueChanged),
                  EventCallback.Factory.Create<string?>(this, value => model.Name = value));
          builder.AddAttribute(3, nameof(InputField.ValueExpression),
                  (System.Linq.Expressions.Expression<Func<string?>>)(() => model.Name));
          builder.CloseComponent();
        }));
    var field = new FieldIdentifier(model, nameof(Model.Name));
    messages.Add(field, "Required");
    await form.InvokeAsync(context.NotifyValidationStateChanged);
    Assert.Contains("Required", form.Markup);
    form.Find("input").Input("Name");
    Assert.True(context.IsModified(field));
    Assert.Equal("Name", model.Name);
  }

  [Fact]
  public async Task NativeResetRestoresOnlyUnboundState()
  {
    var input = Render<InputField>(p => p.Add(x => x.DefaultValue, "original"));
    input.Find("input").Input("changed");
    await input.InvokeAsync(input.Instance.ResetFromBrowser);
    Assert.Equal("original", input.Find("input").GetAttribute("value"));
    var controlled = Render<InputField>(p => p.Add(x => x.Value, "owned"));
    await controlled.InvokeAsync(controlled.Instance.ResetFromBrowser);
    Assert.Equal("owned", controlled.Find("input").GetAttribute("value"));
  }

  [Fact]
  public void PasswordToggleKeepsAccessibleAssociationAndHonorsParent()
  {
    var password = Render<PasswordInput>(p => p.Add(x => x.Id, "secret"));
    Assert.Equal("password", password.Find("input").GetAttribute("type"));
    password.Find("button").Click();
    Assert.Equal("text", password.Find("input").GetAttribute("type"));
    Assert.Equal("secret", password.Find("button").GetAttribute("aria-controls"));
    Assert.Equal("true", password.Find("button").GetAttribute("aria-pressed"));
    var requested = false;
    var controlled = Render<PasswordInput>(p => p.Add(x => x.Visible, false)
        .Add(x => x.VisibleChanged, value => requested = value));
    controlled.Find("button").Click();
    Assert.True(requested);
    Assert.Equal("password", controlled.Find("input").GetAttribute("type"));
  }

  [Fact]
  public void CheckboxGroupPropagatesDisabledAndErrorState()
  {
    var group = Render<CheckboxGroup>(p => p.Add(x => x.Disabled, true)
        .Add(x => x.ErrorText, "Choose an option").Add(x => x.Id, "group")
        .AddChildContent<Checkbox>(c => c.Add(x => x.Label, "Choice")));
    Assert.True(group.Find("input").HasAttribute("disabled"));
    Assert.Equal("true", group.Find("input").GetAttribute("aria-invalid"));
    Assert.Contains("group-error", group.Find("input").GetAttribute("aria-describedby"));
    Assert.False(group.Find("[role=group]").HasAttribute("aria-invalid"));
  }

  [Fact]
  public async Task UnboundIndeterminateCheckboxClearsMixedStateOnNativeReset()
  {
    var checkbox = Render<Checkbox>(p => p.Add(x => x.DefaultValue, (bool?)null));
    Assert.Null(JSInterop.Invocations["syncField"].Last().Arguments[1]);
    await checkbox.InvokeAsync(checkbox.Instance.ResetFromBrowser);
    Assert.Equal(false, JSInterop.Invocations["syncField"].Last().Arguments[1]);
  }

  [Fact]
  public void StatusIconsUseNativeSvgComponents()
  {
    var badge = Render<Badge>(p => p.Add(x => x.Status, BadgeStatus.Success).Add(x => x.ShowIcon, true));
    Assert.Single(badge.FindAll("svg"));
    Assert.Equal("true", badge.Find("svg").GetAttribute("aria-hidden"));
    var message = Render<InlineMessage>(p => p.Add(x => x.Status, InlineMessageStatus.Warning).AddChildContent("Warning"));
    Assert.Single(message.FindAll("svg"));
  }

  [Fact]
  public void SelectRetainsOwnedValueAndRejectsInvalidChoices()
  {
    string? requested = null;
    var select = Render<Select>(p => p.Add(x => x.Label, "Country")
        .Add(x => x.Value, "ch").Add(x => x.ValueChanged, value => requested = value)
        .Add(x => x.Options, [new("ch", "Switzerland"), new("de", "Germany"), new("at", "Austria", true)]));
    select.Find("[role=combobox]").Click();
    Assert.Equal("true", select.Find("[role=combobox]").GetAttribute("aria-expanded"));
    select.FindAll("[role=option]")[2].Click();
    Assert.Null(requested);
    select.FindAll("[role=option]")[1].Click();
    Assert.Equal("de", requested);
    Assert.Equal("Switzerland", select.Find(".ckw-select__value").TextContent);
    Assert.Throws<ArgumentException>(() => Render<Select>(p => p.Add(x => x.Options, [new("", "Invalid")])));
  }

  [Fact]
  public void SegmentedControlSelectsInternallyAndNamesIconOnlyChoices()
  {
    var segments = Render<SegmentedControl>(p => p.Add(x => x.Segments,
        [new("a", "First"), new("b", AccessibleLabel: "Second"), new("c", "Disabled", Disabled: true)]));
    Assert.Equal("true", segments.FindAll("[role=radio]")[0].GetAttribute("aria-checked"));
    segments.FindAll("[role=radio]")[1].Click();
    Assert.Equal("true", segments.FindAll("[role=radio]")[1].GetAttribute("aria-checked"));
    Assert.Equal("Second", segments.FindAll("[role=radio]")[1].GetAttribute("aria-label"));
    Assert.Equal("button", segments.FindAll("[role=radio]")[1].GetAttribute("type"));
    Assert.True(segments.FindAll("[role=radio]")[2].HasAttribute("disabled"));
  }

  private sealed class Model { public string? Name { get; set; } }
}
