using Microsoft.Playwright;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System.Globalization;

namespace yuki_qa_automation_tests.Pages
{
    public class HomePage
    {
        private readonly IPage _page;

        private readonly ILocator _invoicesLink;
        private readonly ILocator _privacyLink;
        private readonly ILocator _homeLink;

        public HomePage(IPage page)
        {
            _page = page;
              // Use the static Configuration from PlaywrightSetup
            var configuration = Setup.PlaywrightSetup.Configuration;
            var homeLocators = configuration.GetSection("Locators:HomePage");

            _invoicesLink = _page.Locator(homeLocators["InvoicesLink"]);
            _privacyLink = _page.Locator(homeLocators["PrivacyLink"]);
            _homeLink = _page.Locator(homeLocators["HomeLink"]);
        }

        public async Task NavigateToHomeAsync()
        {
            await _homeLink.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task NavigateToInvoicesAsync()
        {
            await _invoicesLink.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task NavigateToPrivacyAsync()
        {
            await _privacyLink.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }
}
