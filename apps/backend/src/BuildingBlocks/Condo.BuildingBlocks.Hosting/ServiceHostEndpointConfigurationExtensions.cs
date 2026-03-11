using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;

namespace Condo.BuildingBlocks.Hosting;

public static class ServiceHostEndpointConfigurationExtensions
{
    public static WebApplicationBuilder ConfigureServiceHostEndpoints(this WebApplicationBuilder builder)
    {
        var httpPort = builder.Configuration.GetValue<int?>("ServiceEndpoints:HttpPort")
            ?? throw new InvalidOperationException("ServiceEndpoints:HttpPort is not configured.");

        var grpcPort = builder.Configuration.GetValue<int?>("ServiceEndpoints:GrpcPort")
            ?? throw new InvalidOperationException("ServiceEndpoints:GrpcPort is not configured.");

        builder.WebHost.ConfigureKestrel(options =>
        {
            options.ListenAnyIP(httpPort, listenOptions => listenOptions.Protocols = HttpProtocols.Http1);
            options.ListenAnyIP(grpcPort, listenOptions => listenOptions.Protocols = HttpProtocols.Http2);
        });

        return builder;
    }
}
