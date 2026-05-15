using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Chatbot.Core.Config.Models;
using Chatbot.Core.Config.Loading;
using Chatbot.Core.Config.Validation;
using Chatbot.Core.Services;

using Chatbot.Tui.Startup;

namespace Chatbot.Tui;

/// <summary>
/// Boots the application process, configures dependency injection, and hands control to the startup orchestrator.
/// Reference packages: Microsoft.Extensions.Hosting and Microsoft.Extensions.DependencyInjection.
/// </summary>
/// <remarks>
/// In the project ownership model, Program is the boot layer. It is responsible for
/// process startup, host construction, resolution of the startup entry point, and
/// top-level exception handling.
/// See <see href="https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host">.NET Generic Host documentation</see>
/// for the hosting APIs used here.
/// </remarks>
/// <author>Tristan Brand</author>
/// <seealso cref="Startup.AppRunner"/>
internal static class Program
{
    private static async Task Main(string[] args)
    {
        try
        {
            // The generic host centralizes configuration and service registration for the console app.
            var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
            {
                Args = args,
                ContentRootPath = AppContext.BaseDirectory
            });

            builder.Services.Configure<PathsOptions>(
                builder.Configuration.GetSection("Paths"));

            builder.Services.AddSingleton<IConfigLoader>(
                _ => new ConfigLoader(AppContext.BaseDirectory));

            builder.Services.AddSingleton<IConfigValidator<ChatbotConfig>, ChatbotConfigValidator>();
            builder.Services.AddSingleton<IConfigValidator<DisplayConfig>, DisplayConfigValidator>();
            builder.Services.AddSingleton<IClock, SystemClock>();
            builder.Services.AddSingleton<IRandomProvider, SystemRandomProvider>();

            builder.Services.AddSingleton<AppRunner>();

            using var host = builder.Build();

            var runner = host.Services.GetRequiredService<AppRunner>();
            await runner.RunAsync();
        }
        catch (FileNotFoundException ex)
        {
            Console.Error.WriteLine($"Missing file: {ex.FileName}");
            Environment.ExitCode = 2;
        }
        catch (InvalidOperationException ex)
        {
            Console.Error.WriteLine($"Invalid operation detected: {ex.Message}");
            Environment.ExitCode = 3;
        }
        catch (OperationCanceledException)
        {
            Console.Error.WriteLine("Session cancelled.");
            Environment.ExitCode = 4;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
