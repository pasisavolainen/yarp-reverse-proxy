using GlassProxy.Common.Resources;
using Microsoft.Extensions.Configuration;

namespace GlassProxy.Common.Configuration;

/// <summary>
/// Reverse proxy configuration.
/// </summary>
public static class ReverseProxyConfiguration
{
    /// <summary>
    /// Configures this instance.
    /// </summary>
    /// <returns>Configuration.</returns>
    public static IConfiguration Configure(ConfigurationBuilder? builder = null)
        => (builder ?? new ConfigurationBuilder())
            .AddJsonFile(Settings.AppSettingsFileName, optional: false, reloadOnChange: true)
            .Build();
}