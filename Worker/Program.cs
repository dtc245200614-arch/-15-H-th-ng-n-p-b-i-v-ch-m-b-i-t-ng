using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<Worker.GradingService>();
builder.Services.AddHostedService<Worker.Worker>();

var host = builder.Build();
host.Run();
