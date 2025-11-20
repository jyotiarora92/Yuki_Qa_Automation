using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using System.IO;
using System;

namespace yuki_qa_automation_tests.Pages
{
    public class InvoicesPage
    {
        private readonly IPage _page;
        private readonly string _url;
        private readonly string _amountCellsSelector;
        private readonly string _summaryValueSelector;
        private readonly string _rowSelector;
        private readonly string _amountCellSelector;

        public InvoicesPage(IPage page)
        {
            _page = page;

            // Using static Configuration from PlaywrightSetup
            var configuration = Setup.PlaywrightSetup.Configuration;

            _url = configuration["Urls:InvoicesPage"];
            _amountCellsSelector = configuration["Locators:InvoicesPage:AmountCells"];
            _summaryValueSelector = configuration["Locators:InvoicesPage:SummaryValue"];
            _rowSelector = configuration["Locators:InvoicesPage:Row"];
            _amountCellSelector = configuration["Locators:InvoicesPage:AmountCell"];
        }

        public async Task GoToAsync()
        {
            await _page.GotoAsync(_url);
        }

        private ILocator AmountCells => _page.Locator(_amountCellsSelector);
        private ILocator SummaryValue => _page.Locator(_summaryValueSelector);

        public async Task<decimal[]> GetInvoiceAmountsAsync()
        {
            int count = await AmountCells.CountAsync();
            decimal[] amounts = new decimal[count];

            for (int i = 0; i < count; i++)
            {
                var text = await AmountCells.Nth(i).InnerTextAsync();
                amounts[i] = decimal.Parse(text.Replace(" EUR", ""), CultureInfo.InvariantCulture);
            }

            return amounts;
        }

        public async Task<decimal> GetSummaryAmountAsync()
        {
            var text = await SummaryValue.InnerTextAsync();
            return decimal.Parse(text.Replace(" EUR", ""), CultureInfo.InvariantCulture);
        }

        public async Task<decimal> GetInvoiceAmountByNumberAsync(string invoiceNumber)
        {
            var row = _page.Locator(_rowSelector).Filter(new() { HasTextString = invoiceNumber }).First;
            if (await row.CountAsync() == 0)
                throw new ArgumentException($"Invoice number '{invoiceNumber}' not found.");

            string amountText = await row.Locator(_amountCellSelector).InnerTextAsync();
            return decimal.Parse(amountText.Replace(" EUR", ""), CultureInfo.InvariantCulture);
        }
    }
}
