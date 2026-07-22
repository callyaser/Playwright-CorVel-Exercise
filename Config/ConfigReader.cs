using Microsoft.Extensions.Configuration;

namespace Playwright_CorVel_Exercise.Config;

public static class ConfigReader
{
    private static readonly IConfigurationRoot _configuration;

    static ConfigReader()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();
    }

    public static AppSettings AppSettings => _configuration.Get<AppSettings>()!;
}