using Microsoft.Extensions.Options;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace Peppermint.ReverseProxy.Transforms;

public class LoggingTransform(IOptionsMonitor<CaptureOptions> options) : ITransformProvider
{
    public void Apply(TransformBuilderContext context)
    {
        context.AddRequestTransform(tranformContext => 
        {
            if (!options.CurrentValue.Enabled)
                return default;

            Console.WriteLine($"[Request] {tranformContext.HttpContext.Request.Method} {tranformContext.HttpContext.Request.Path}");

            return default;
        });
        context.AddResponseTransform(transformContext =>
        {
            if (!options.CurrentValue.Enabled)
                return default;

            Console.WriteLine($"[Response] {transformContext.HttpContext.Response.StatusCode} for {transformContext.HttpContext.Request.Path}");
            var data = transformContext.ProxyResponse?.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
            if (data != null)
                Console.WriteLine($"[Response Body]:\n{System.Text.Encoding.UTF8.GetString(data)}");
            return default;
        });
    }

    #region Validation
    public void ValidateCluster(TransformClusterValidationContext context)
    {
    }

    public void ValidateRoute(TransformRouteValidationContext context)
    {
    }
    #endregion
}
