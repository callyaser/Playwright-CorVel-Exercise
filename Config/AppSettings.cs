using Playwright_CorVel_Exercise.Factories;

namespace Playwright_CorVel_Exercise.Config;

public class AppSettings
{
    public BrowserType Browser { get; set; } = BrowserType.Chromium;

    public bool Headless { get; set; }

    public string BaseUrl { get; set; } = "";
}