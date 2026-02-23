using Microsoft.Playwright;
using NUnit.Framework;

public class CreateQuotationPage : BasePage
{
    public CreateQuotationPage(IPage page) : base(page) { }

    private ILocator CustomerItems => Page.Locator("li.list-group-item");
    private ILocator LoadTypeDropdown => Page.GetByLabel("Load type");
    private ILocator ModalityDropdown => Page.GetByLabel("Modality");

    public async Task CreateQuoteAsync(QuoteRequest request)
    {
        await SelectCustomer(request.CustomerName);
        await SelectLoadType(request.LoadType);
        await SelectModality(request.LoadType, request.Modality);
        await EnterRoute(request.Origin, request.Destination);
        await CreateQuotation();
        await ValidateOffers();
    }

    public async Task SelectCustomer(string customerName)
    {
        var customer = CustomerItems.Filter(new()
        {
            Has = Page.Locator("h6", new() { HasTextString = customerName })
        });

        await customer.First.WaitForAsync();
        await customer.First.ClickAsync();
    }

    public async Task SelectLoadType(LoadType type)
    {
        await LoadTypeDropdown.ClickAsync();

        string option = type switch
        {
            LoadType.FullLoad => "Full Load",
            LoadType.PartialLoad => "Partial Load",
            _ => throw new ArgumentOutOfRangeException()
        };

        await Page.GetByRole(AriaRole.Option, new() { Name = option })
                  .ClickAsync();
    }

    public async Task SelectModality(LoadType loadType, Modality modality)
    {
        // Validar que la modalidad es válida para el LoadType
        var validModalities = GetValidModalitiesForLoadType(loadType);
        if (!validModalities.Contains(modality))
        {
            throw new ArgumentException($"La modalidad {modality} no es válida para {loadType}. Modalidades disponibles: {string.Join(", ", validModalities)}");
        }

        await ModalityDropdown.ClickAsync();
        string option = modality.ToString();
        await Page.GetByRole(AriaRole.Option, new() { Name = option })
                  .ClickAsync();
    }

    private List<Modality> GetValidModalitiesForLoadType(LoadType loadType)
    {
        return loadType switch
        {
            LoadType.FullLoad => new List<Modality> { Modality.Ocean, Modality.Truck },
            LoadType.PartialLoad => new List<Modality> { Modality.Air, Modality.Ocean, Modality.Truck },
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public async Task EnterRoute(string origin, string destination)
    {
        await Page.GetByPlaceholder("Origin").FillAsync(origin);
        await Page.GetByPlaceholder("Destination").FillAsync(destination);
    }

    public async Task CreateQuotation()
    {
        await Page.GetByRole(AriaRole.Button, new() { Name = "Create quotation" })
                  .ClickAsync();
    }

    public async Task ValidateOffers()
    {
        await Page.GetByText("Offers").WaitForAsync();
        Assert.Pass("Offers displayed correctly");
    }
}