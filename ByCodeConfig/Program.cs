using ByCodeConfig;
using Serilog;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddSerilog(config =>
{
    var template = "{{ date-time: {@t}, level: {@l}, event-id: {@i}, trace-id: {@tr}, message-template: {@mt}, message: {@m}, sp: {@sp}, source-context: {Inspect(@p).SourceContext} parameters: {@p}, {#if @x is not null}   message: \"{@x}\" {#end} }}\n";

    config
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)

    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u4}] {SourceContext}: {Message}{NewLine}{Exception}{NewLine}")
    .WriteTo.Console(formatter: new Serilog.Templates.ExpressionTemplate(template, theme: Serilog.Templates.Themes.TemplateTheme.Literate))
    .WriteTo.Console(new Serilog.Formatting.Compact.RenderedCompactJsonFormatter())
    .WriteTo.Console(new MyLogFormatter())
    ;
});

var host = builder.Build();

await host.RunAsync();