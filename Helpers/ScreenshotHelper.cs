using Microsoft.Playwright;

namespace Playwirght_CorVel_Exercise.Helpers;
public static class ScreenshotHelper
{
    public static async Task CaptureAsync(IPage page)
    {
        Directory.CreateDirectory("Screenshots");
        var fileName = $"{TestContext.CurrentContext.Test.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.png";

        await page.ScreenshotAsync(new PageScreenshotOptions()
        {
            Path = Path.Combine("Screenshots", fileName)
        });
    }
}