using Microsoft.Playwright;
using Playwright_CorVel_Exercise.Factories;

namespace Playwirght_CorVel_Exercise.ResourceManager;

public static class BrowserManager
{
    private static IPlaywright? _playwright;
    private static IBrowser? _browser;

    public static async Task<IBrowser> GetBrowserAsync()
    {
        if (_browser != null)
            return _browser;

        _playwright = await Playwright.CreateAsync();
        _browser = await BrowserFactory.CreateBrowserAsync(_playwright);

        return _browser;
    }

    public static async Task DisposeAsync()
    {
        if (_browser != null)
        {
            await _browser.CloseAsync();
            _browser = null;
        }

        _playwright?.Dispose();
        _playwright = null;
    }
}