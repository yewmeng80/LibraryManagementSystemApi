using Serilog;

namespace LibraryManagementSystemApi.Logging;

public static class SerilogConfigurator
{
    public static void ConfigureLogging(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, loggerConfiguration) =>
        {
            loggerConfiguration
                .Enrich.FromLogContext()
                .WriteTo.Console();

            // TODO: QA/Production log destination not yet decided (e.g. Splunk, Datadog).
            // Once chosen, add the sink here for non-Development environments, e.g.:
            // if (!context.HostingEnvironment.IsDevelopment())
            // {
            //     loggerConfiguration.WriteTo.<Sink>(...);
            // }
        });
    }
}
