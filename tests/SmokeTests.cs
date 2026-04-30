

using Microsoft.Playwright.MSTest;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using pages;
using Utils;

namespace tests;

[TestClass]
public class NavigationTests : PageTest
{


    [TestMethod]
    [TestCategory("Smoke")]
    public async Task VerifyMenuNavigations()
    {
        await TraceUtils.StartTrace(Context);

        var navMenuPg = new NavMenuPage(Page);
        await Page.GotoAsync(Environment.GetEnvironmentVariable("BASE_URL"));

        await navMenuPg.VerifyCompanyMenuLinkNav();
        await navMenuPg.VerifyInsuranceMenuNav();

        await TraceUtils.StopTrace(Context, TestContext);
    }

    [TestMethod]
    [TestCategory("Smoke")]
    public async Task EnterContactInfo()
    {
        await TraceUtils.StartTrace(Context);

        var navMenuPg = new NavMenuPage(Page);
        var contactPg = new ContactPage(Page);

        await Page.GotoAsync(Environment.GetEnvironmentVariable("BASE_URL"));
        await navMenuPg.NavigateToContact();
        await contactPg.FillContactForm();
        await TraceUtils.StopTrace(Context, TestContext);
    }

}