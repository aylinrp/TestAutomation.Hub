using Microsoft.Playwright;
using Reqnroll;

[Binding]
public class TestHooks
{
    private readonly ScenarioContext _scenario;
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public TestHooks(ScenarioContext scenario)
    {
        _scenario = scenario;
    }

    [BeforeScenario]
    public async Task Setup()
    {
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = false });
        var page = await _browser.NewPageAsync();

        _scenario["PAGE"] = page;
    }

    [AfterScenario]
    public async Task TearDown()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();
    }
}
