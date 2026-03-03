using ByCodeConfig;
using Serilog;
using Serilog.Enrichers.Datadog.OpenTelemetry;
using Serilog.Events;
using System.Diagnostics;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddHostedService<ExampleWorker>();

builder.Services.AddSingleton((a) =>
{
    var source = new ActivitySource(Environment.MachineName, "1.0.0");

    ActivitySource.AddActivityListener(new ActivityListener
    {
        ShouldListenTo = s => s.Name == source.Name,
        Sample = (ref options) => ActivitySamplingResult.AllDataAndRecorded,
        SampleUsingParentId = (ref options) => ActivitySamplingResult.AllDataAndRecorded
    });

    return source;
});

builder.Services.AddSerilog(config =>
{
    config
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .Enrich.WithDatadogTraceId()
    .Enrich.WithDatadogSpanId()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss zzz} {Level:u3}] [{SourceContext} trace:{dd.trace_id} span: {dd.span_id}]{NewLine}{Message}{NewLine}{Exception}{NewLine}");
});

var host = builder.Build();

await host.RunAsync();