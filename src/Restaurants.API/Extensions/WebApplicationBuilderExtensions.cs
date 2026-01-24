using Serilog;

namespace Restaurants.API.Extensions;

internal static class WebApplicationBuilderExtensions
{
    internal static void ConfigureLogging(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, configuration) =>
            configuration.ReadFrom.Configuration(context.Configuration)
        );
    }
}