using Microsoft.Extensions.Logging;
using Serilog;

namespace Infrastructure.Logging;

public static class LoggingConfiguration
{
    public static ILoggingBuilder AddAssessmentLogging(this ILoggingBuilder logging)
    {
        logging.ClearProviders();
        logging.AddSerilog(new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .CreateLogger(), dispose: true);
        return logging;
    }
}
