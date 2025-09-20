using Aspire.Hosting.Lifecycle;

namespace OroNugetServer.AppHost;

internal static class AppHostExtensions
{

    public static void AddForwardedHeaders(this IDistributedApplicationBuilder builder)
    {
        builder.Services.TryAddLifecycleHook<AddForwardedHeadersHook>();
    }

    private class AddForwardedHeadersHook : IDistributedApplicationLifecycleHook
    {
        public static Task InStartAsync(DistributedApplicationModel model, CancellationToken cancellationToken = default)
        {
            foreach (var m in model.GetProjectResources())
            {
                m.Annotations.Add(new EnvironmentCallbackAnnotation(callback =>
                {
                    callback.EnvironmentVariables["ASPNETCORE_FORWARDEDHEADERS_ENABLED"] = true;
                }));
            }

            return Task.CompletedTask;
        }
    }
}