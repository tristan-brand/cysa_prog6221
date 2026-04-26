using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ST10467724_POE_ChatBot.Config.Models;
using ST10467724_POE_ChatBot.Config.Loading;
using ST10467724_POE_ChatBot.Config.Validation;
using ST10467724_POE_ChatBot.Services;
using ST10467724_POE_ChatBot.Startup;

namespace ST10467724_POE_ChatBot;

/// <summary>
/// Boots the application process, configures dependency injection, and hands control to the startup orchestrator.
/// Reference packages: Microsoft.Extensions.Hosting and Microsoft.Extensions.DependencyInjection.
/// </summary>
/// <remarks>
/// In the project ownership model, Program is the boot layer. It is responsible for
/// process startup, host construction, resolution of the startup entry point, and
/// top-level exception handling.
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

            builder.Services.AddSingleton<IConfigValidator<PromptConfig>, PromptConfigValidator>();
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
