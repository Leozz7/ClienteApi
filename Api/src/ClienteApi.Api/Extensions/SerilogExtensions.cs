using Microsoft.AspNetCore.Builder;
using Serilog;

namespace ClienteApi.Api.Extensions;

public static class SerilogExtensions
{
    public static ConfigureHostBuilder AddSerilogLogging(this ConfigureHostBuilder host)
    {
        host.UseSerilog((context, services, configuration) => configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext());

        return host;
    }
}
