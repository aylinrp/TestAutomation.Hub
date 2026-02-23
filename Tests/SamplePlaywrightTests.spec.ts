using System.Text.RegularExpressions;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace TestAutomation.Hub.Tests;

public class SamplePlaywrightTests : PageTest
{
    [Test]
    public async Task PlaywrightExample_ShouldOpenSite()
    {
        await Page.GotoAsync("https://playwright.dev/");
        await Expect(Page).ToHaveTitleAsync(new Regex("Playwright", RegexOptions.IgnoreCase));
    }
}
