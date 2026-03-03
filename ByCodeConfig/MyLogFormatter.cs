public class MyLogFormatter : Serilog.Formatting.ITextFormatter
{
    public void Format(Serilog.Events.LogEvent logEvent, TextWriter output)
    {
        var log = $$"""
            {
            "level": "{{logEvent.Level}}",
            "dateTime": "{{logEvent.Timestamp:o}}"
            "spanId": "{{logEvent.SpanId}}",
            "traceId": "{{logEvent.TraceId}}",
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