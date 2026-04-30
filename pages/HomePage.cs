

using System.Text.RegularExpressions;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace pages;

public class HomePage
{
    private readonly IPage _page;
    public ILocator _lnkReinsurance;



    public HomePage(IPage page)
    {
        _page = page;
        _lnkReinsurance = _page.Locator("//li[@class='nav-item-desktop']//a[text()='Reinsurance']");
    }


    public async Task NavigateToReInsurance()
    {
        await _lnkReinsurance.ClickAsync();
        await Expect(_page).ToHaveURLAsync(new Regex("safety-national-re"));

    }


}