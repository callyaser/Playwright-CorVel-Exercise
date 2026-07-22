using Microsoft.Playwright;
using Playwright_CorVel_Exercise.Config;

namespace Playwright_CorVel_Exercise.Factories;
public static class BrowserFactory
{
    public static async Task<IBrowser> CreateBrowserAsync(IPlaywright playwright)
    {
        var browserType = ConfigReader.AppSettings.Browser;

        var options = new BrowserTypeLaunchOptions
        {
            Headless = ConfigReader.AppSettings.Headless
        };

        switch (browserType)
        {
            case BrowserType.Chromium:
                return await playwright.Chromium.LaunchAsync(options);

            case BrowserType.Firefox:
                return await playwright.Firefox.LaunchAsync(options);

            case BrowserType.Webkit:
                return await playwright.Webkit.LaunchAsync(options);

            default:
                throw new ArgumentOutOfRangeException(nameof(browserType));
        }
    }
}