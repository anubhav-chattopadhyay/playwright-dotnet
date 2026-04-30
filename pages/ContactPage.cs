
using Microsoft.Playwright;
using Bogus;

public class ContactPage
{
    private readonly IPage _page;
    public ContactPage(IPage page) => _page = page;

    public ILocator TxtFirstName => _page.Locator("//input[@name='your-name']");
    public ILocator TxtEmail => _page.Locator("//input[@name='your-email']");
    public ILocator TxtYoursubject => _page.Locator("//input[@name='your-subject']");
    public ILocator TxtCompany => _page.Locator("//input[@name='Company']");
    public ILocator TxtPhoneNumber => _page.Locator("//input[@name='PhoneNumber']");
    public ILocator TxtState => _page.Locator("//input[@name='State']");
    public ILocator TxtCity => _page.Locator("//input[@name='City']");
    public ILocator TxtZipCode => _page.Locator("//input[@name='Zipcode']");
    public ILocator TxtMessage => _page.Locator("//textarea[@name='your-message']");


    public async Task FillContactForm()
    {
        var faker = new Bogus.Faker();
        await TxtFirstName.FillAsync(faker.Name.FullName());
        await TxtEmail.FillAsync(faker.Internet.Email());
        await TxtYoursubject.FillAsync(faker.Random.AlphaNumeric(15));
        await TxtCompany.FillAsync(faker.Company.CompanyName());
        await TxtPhoneNumber.FillAsync(faker.Phone.PhoneNumber("##########"));
        await TxtState.FillAsync(faker.Address.State());
        await TxtCity.FillAsync(faker.Address.City());
        await TxtZipCode.FillAsync(faker.Address.ZipCode());
        await TxtMessage.FillAsync(faker.Random.AlphaNumeric(50));
    }



}