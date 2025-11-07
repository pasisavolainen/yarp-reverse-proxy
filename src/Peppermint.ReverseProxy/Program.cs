using System.Runtime.CompilerServices;
using GlassProxy.Common;
using GlassProxy.Common.Configuration;
using GlassProxy.Common.Resources;

[assembly: InternalsVisibleTo("Peppermint.ReverseProxy.Tests")]

namespace Peppermint.ReverseProxy;

/// <summary>
/// Startup program.
/// </summary>
public class Program
{
    /// <summary>
    /// Prevents a default instance of the <see cref="Program"/> class from being created.
    /// </summary>
    private Program() { }

    /// <summary>
    /// Defines the entry point of the application.
    /// </summary>
    /// <param name="args">The arguments.</param>
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var services = builder.Services;

        // Configuration
        var config = ReverseProxyConfiguration.Configure();

        services.AddOptions<CaptureOptions>()
            .BindConfiguration("Capture")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Dependencies injection
        services.AddDefaultLogging(config);
        services.AddYarpReverseProxy(builder);
        services.AddHttpLogging(httpLogger =>
        {
            httpLogger.CombineLogs = true;
        });

        var app = builder.Build();

        app.UseRouting();
        app.UseWebSockets();
        app.UseResponseCompression();
        app.UseHttpLogging();
        app.UseHealthChecks(Settings.HealthEndpoint);
        app.UseCertificateForwarding();
        app.UseResponseCaching();

        // Register the reverse proxy routes
        app.MapReverseProxy();

        app.Logger.LogInformation(
            message: Logs.Welcome,
            DateTime.Now.ToShortTimeString());

        app.Run();
    }
}