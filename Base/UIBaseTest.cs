using Microsoft.Playwright;
using NUnit.Framework.Interfaces;
using Playwirght_CorVel_Exercise.Helpers;
using Playwirght_CorVel_Exercise.ResourceManager;

namespace Playwright_CorVel_Exercise.Base;

public abstract class UIBaseTest
{
    protected IBrowserContext Context = null!;
    protected IPage Page = null!;

    [SetUp]
    public async Task TestSetup()
    {
        var browser = await BrowserManager.GetBrowserAsync();
        Context = await browser.NewContextAsync();
        await Context.Tracing.StartAsync(new()
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
        Page = await Context.NewPageAsync();
    }

    [TearDown]
    public async Task TestTearDown()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
            {
                await ScreenshotHelper.CaptureAsync(Page);

                await Context.Tracing.StopAsync(new()
                {
                    Path = $"Traces/{TestContext.CurrentContext.Test.Name}.zip"
                });
            }
            else
            {
                await Context.Tracing.StopAsync();
            }
        }
        finally
        {
            await Context.CloseAsync();
        }
    }
}