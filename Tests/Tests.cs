using Playwright_CorVel_Exercise.Base;
using Playwright_CorVel_Exercise.Config;

namespace Playwirght_CorVel_Exercise.Tests;

[TestFixture]
public class Tests : UIBaseTest
{
    [SetUp]
    public void Setup()
    {
        //Class specific set up 
    }

    [Test]
    public async Task Test1()
    {
       await Page.GotoAsync(ConfigReader.AppSettings.BaseUrl);
       await Page.FillAsync("dfsfd","fsd");
    }
}