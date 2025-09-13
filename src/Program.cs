using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<BrokerOptions>()
    .Bind( builder.Configuration )
    .Validate( o => o.Port > 0, "Port must be greater than 0" )
    .Validate( o => o.BufferSize >= BrokerOptions.MIN_BUFFER_SIZE && o.BufferSize <= BrokerOptions.MAX_BUFFER_SIZE, $"BufferSize must be between {BrokerOptions.MIN_BUFFER_SIZE} and {BrokerOptions.MAX_BUFFER_SIZE}" )
    .ValidateOnStart();

builder.Services.AddHostedService<BrokerService>();

var serviceName = builder.Configuration["name"];
if(!string.IsNullOrWhiteSpace( serviceName ))
{
    builder.Services.AddWindowsService( options =>
    {
        options.ServiceName = BrokerOptions.GetServiceName(serviceName);
    } );
}

var host = builder.Build();

host.Run();
