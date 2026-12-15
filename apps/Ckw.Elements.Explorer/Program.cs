using Ckw.Elements.Explorer.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Error", createScopeForErrors: true);
  // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
  app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
foreach (var document in new[] { "DESIGN.md", "llms.txt", "llms-full.txt", "ckw-components.md", "ckw-prototyping.md" })
{
  app.MapGet($"/{document}", () =>
    Results.File(Path.Combine(AppContext.BaseDirectory, "Data", document), "text/plain; charset=utf-8"));
}
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
