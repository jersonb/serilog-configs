using AppSettingsConfig;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Logging.ClearProviders();

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration).Enrich.FromLogContext()
    .CreateLogger();

builder.Logging.AddSerilog();

builder.Services.AddSerilog();

var host = builder.Build();

host.Run();
