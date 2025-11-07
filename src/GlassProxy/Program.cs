using GlassProxy.Common;
using GlassProxy.Common.Configuration;
using GlassProxy.Common.Resources;
using GlassProxy.Components;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;

// Configuration
var config = ReverseProxyConfiguration.Configure();

services.AddOptions<CaptureOptions>()
            .BindConfiguration("Capture")
            .ValidateDataAnnotations()
            .ValidateOnStart();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Dependencies injection
services.AddDefaultLogging(config);
services.AddYarpReverseProxy(builder);
services.AddHttpLogging(httpLogger =>
{
    httpLogger.CombineLogs = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    // app.UseHsts();
}
// app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseRouting();
app.UseWebSockets();
app.UseResponseCompression();
app.UseHttpLogging();
app.UseHealthChecks(Settings.HealthEndpoint);
app.UseCertificateForwarding();
app.UseResponseCaching();

// Register the reverse proxy routes
app.MapReverseProxy();

// Host the app under /ui
app.UsePathBase("/ui");
app.MapBlazorHub("/ui/_blazor");
app.UseStaticFiles("/ui");

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Logger.LogInformation(
            message: Logs.Welcome,
            DateTime.Now.ToShortTimeString());

app.Run();
