using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;

[Binding]
public class HubQuotationSteps
{
    private readonly IPage _page;
    private readonly HubLoginPage _login;
    private readonly CreateQuotationPage _quotation;

    public HubQuotationSteps(ScenarioContext context)
    {
        _page = (IPage)context["PAGE"];
        _login = new HubLoginPage(_page);
        _quotation = new CreateQuotationPage(_page);
    }

    [Given(@"the user logs into Hub")]
    public async Task GivenUserLogsIntoHub()
    {
        await _login.NavigateAsync();
        await _login.LoginAsync(
            "aylinrp1991@yopmail.com",
            "0TK7mSEkWy@5V3Q");

        // Validate we are no longer on login fields after authentication.
        var usernameVisible = await _page.Locator("#username").IsVisibleAsync();
        Assert.That(usernameVisible, Is.False, "No se completo el login correctamente");
    }

    [Given(@"the user navigates to Quotations")]
    public async Task GivenUserNavigatesToQuotations()
    {
        // Navigate directly to Quotations and validate by URL.
        await _page.GotoAsync("https://hub.next.qwykportals.com/quotations");
        var isQuotationsUrl = _page.Url.Contains("/quotations", StringComparison.OrdinalIgnoreCase);
        Assert.That(isQuotationsUrl, Is.True, "No se mostro la pagina de Quotations correctamente");
    }

    [When(@"the user creates a (.*) quotation with modality (.*)")]
    public async Task WhenUserCreatesQuotation(string loadType, string modality)
    {
        var request = new QuoteRequest
        {
            LoadType = Enum.Parse<LoadType>(loadType.Replace(" ", "")),
            Modality = Enum.Parse<Modality>(modality),
            Origin = "Hamburg, HH",
            Destination = "Brisbane, QLD",
            CustomerName = "Automation Aylin"
        };

        await _quotation.CreateQuoteAsync(request);
    }

    [When(@"the user creates an LCL quotation")]
    public async Task WhenUserCreatesAnLclQuotation()
    {
        await GivenUserNavigatesToQuotations();
        await WhenUserCreatesQuotation("Partial Load", "Ocean");
    }
}




