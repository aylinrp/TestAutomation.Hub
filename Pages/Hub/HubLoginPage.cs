using Microsoft.Playwright;

public class HubLoginPage : BasePage
{
    public HubLoginPage(IPage page) : base(page) { }

    public async Task NavigateAsync()
    {
        await Page.GotoAsync("https://hub.next.qwykportals.com/");
    }

    public async Task LoginAsync(string user, string pass)
    {
        await Page.FillAsync("#username", user);
        await Page.ClickAsync("button[type='submit']");

        await Page.FillAsync("#password", pass);
        await Page.ClickAsync("button[type='submit']");

        // Let post-login navigation settle; caller validates the destination.
        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await Page.WaitForTimeoutAsync(2000);
    }
}
