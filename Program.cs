using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<BrokerOptions>(builder.Configuration);
builder.Services.AddHostedService<BrokerService>();
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "MiroBroker";
});

var host = builder.Build();

host.Run();
