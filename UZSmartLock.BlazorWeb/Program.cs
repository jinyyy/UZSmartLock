using UZSmartLock.BlazorWeb.Components;
using UZSmartLock.Core;

var builder = WebApplication.CreateBuilder(args);

// Fügt die Blazor UI-Komponenten hinzu
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Unser Gehirn (AccessControlService) wird für die Webseite registriert!
builder.Services.AddSingleton<AccessControlService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run(); // Startet den echten Web-Server!