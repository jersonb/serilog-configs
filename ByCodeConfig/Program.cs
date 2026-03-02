using ByCodeConfig;
using Serilog;
using Serilog.Enrichers.Datadog.OpenTelemetry;
using Serilog.Events;
using Serilog.Formatting;
using System.Diagnostics;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddSingleton((a) =>
{
    var source = new ActivitySource("Sample.DistributedTracing", "1.0.0");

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
    var template = "{{ date-time: {@t}, level: {@l}, event-id: {@i}, trace-id: {@tr}, message-template: {@mt}, message: {@m}, sp: {@sp}, source-context: {Inspect(@p).SourceContext} parameters: {@p}, {#if @x is not null}   message: \"{@x}\" {#end} }}\n";

    config
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    //.Enrich.WithProcessId()
    //.Enrich.WithThreadId()
    //.Enrich.WithProcessName()
    .Enrich.FromLogContext()
    .Enrich.WithDatadogTraceId()
    .Enrich.WithDatadogSpanId()
    //.WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {ProcessId} {ProcessName} {SourceContext}:{NewLine}{Message}{NewLine}{Exception}")
    //.WriteTo.Console(new ExpressionTemplate(template))
    //.WriteTo.Console(new Serilog.Formatting.Compact.RenderedCompactJsonFormatter())
    .WriteTo.Console(new MyLogFormatter())
    ;
});

var host = builder.Build();

await host.RunAsync();

public class MyLogFormatter : ITextFormatter
{
    public void Format(LogEvent logEvent, TextWriter output)
    {
        var log = $$"""
            {
            "level": "{{logEvent.Level}}",
            "dateTime": "{{logEvent.Timestamp:o}}"
            "spanId": "{{logEvent.Properties.GetValueOrDefault("dd.span_id")}}",
            "traceId": "{{logEvent.Properties.GetValueOrDefault("dd.trace_id")}}",
            "sourceContext": {{logEvent.Properties.GetValueOrDefault("SourceContext")}},
            "messageTemplate": "{{logEvent.MessageTemplate}}",
            "properties": [
            {{string.Join(",\n", logEvent.Properties.Select(p => $"\"{p.Key}\": {p.Value}"))}}
            ]
            """;
        if (logEvent.Exception is not null)
        {
            log += $"""
            ,
            "exception": "{logEvent.Exception}"
            """;
        }

        log += "}";
        output.WriteLine(log);
    }
}