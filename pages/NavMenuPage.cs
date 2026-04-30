using System.Text.RegularExpressions;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

public class NavMenuPage
{
    private readonly IPage _page;

    public NavMenuPage(IPage page) => _page = page;
    public ILocator LnkCompanyMenu => _page.Locator("//li[@class='nav-item-desktop']//a[text()='Company']");
    public ILocator LnkAboutUs => _page.Locator("//li[@class='nav-item-desktop']//span[text()='About Us']");
    public ILocator LnkAboutSafetyVideo => _page.Locator("//li[@class='nav-item-desktop']//span[text()='About Safety National Video']");
    public ILocator LnkCareers => _page.Locator("//li[@class='nav-item-desktop']//span[text()='Careers']");
    public ILocator LnkOurCultureVideo => _page.Locator("//li[@class='nav-item-desktop']//span[text()='Our Culture Video']");
    public ILocator LnkContactMenu => _page.Locator("//li[@class='nav-item-desktop']//span[text()='Contact']");
    public ILocator Lnk80Years => _page.Locator("//li[@class='nav-item-desktop']//span[text()='80 Years of Progress']");
    public ILocator LnkMidlandCompanies => _page.Locator("//li[@class='nav-item-desktop']//span[text()='Midlands Companies']");
    public ILocator LnkInsuranceMenu => _page.Locator("//li[@class='nav-item-desktop']//a[text()='Insurance']");
    public ILocator LnkSolutions => _page.Locator("//li[@class='nav-item-desktop']//span[text()='Solutions']");
    public ILocator LnkSelfInsurance => _page.Locator("//li[@class='nav-item-desktop']//span[text()='Self-Insurance']");
    public ILocator LnkInsuranceSolutions => _page.Locator("//li[@class='nav-item-desktop']//span[text()='Insurance Solutions']");
    public ILocator LnkBrochures => _page.Locator("//li[@class='nav-item-desktop']//span[text()='Brochures']");
    public ILocator LnkApplications => _page.Locator("//li[@class='nav-item-desktop']//span[text()='Applications']");


    public async Task VerifyCompanyMenuLinkNav()
    {
        await VerifyMenuNav(LnkCompanyMenu, LnkAboutUs, "about-us");
        await VerifyMenuNav(LnkCompanyMenu, LnkAboutSafetyVideo, "about-safety-national-video");
        await VerifyMenuNav(LnkCompanyMenu, LnkCareers, "careers-page");
        await VerifyMenuNav(LnkCompanyMenu, LnkOurCultureVideo, "our-culture-video");
        await VerifyMenuNav(LnkCompanyMenu, LnkContactMenu, "contact");
        await VerifyMenuNav(LnkCompanyMenu, Lnk80Years, "80th-anniversary-timeline");
        await VerifyMenuNav(LnkCompanyMenu, LnkMidlandCompanies, "midlands-landing");
    }

    public async Task VerifyInsuranceMenuNav()
    {
        await VerifyMenuNav(LnkInsuranceMenu, LnkSolutions, "sn-solutions");
        await VerifyMenuNav(LnkInsuranceMenu, LnkSelfInsurance, "why-self-insurance");
        await VerifyMenuNav(LnkInsuranceMenu, LnkInsuranceSolutions, "insurance-solutions");
        await VerifyMenuNav(LnkInsuranceMenu, LnkBrochures, "brochures");
        await VerifyMenuNav(LnkInsuranceMenu, LnkApplications, "applications");
    }


    public async Task VerifyMenuNav(ILocator menuLink, ILocator subMenuLink, String expectedUrl)
    {
        await menuLink.HoverAsync();
        await subMenuLink.ClickAsync();
        await Expect(_page).ToHaveURLAsync(new Regex(expectedUrl));
    }

    public async Task NavigateToContact()
    {
        await VerifyMenuNav(LnkCompanyMenu, LnkContactMenu, "contact");
    }


}