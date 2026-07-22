
using Playwirght_CorVel_Exercise.ResourceManager;

namespace Playwright_CorVel_Exercise.SetupFixture;

[SetUpFixture]
public class GlobalSetup
{
    [OneTimeTearDown]
    public async Task GlobalCleanup()
    {
        await BrowserManager.DisposeAsync();
    }
}