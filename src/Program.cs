using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<BrokerOptions>()
    .Bind(builder.Configuration)
    .Validate(o => o.Port > 0, "Port must be greater than 0")
    .ValidateOnStart();

builder.Services.AddHostedService<BrokerService>();
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "MiroBroker";
});

var host = builder.Build();

host.Run();
