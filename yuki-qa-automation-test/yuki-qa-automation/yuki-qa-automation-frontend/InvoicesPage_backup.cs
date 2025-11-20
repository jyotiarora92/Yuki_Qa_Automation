using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Playwright;

namespace yuki_qa_automation_tests.Pages
{
    public class InvoicesPage
    {
        private readonly IPage _page;

        private readonly string _url = "https://localhost:5001/Home/Invoices";

        public InvoicesPage(IPage page)
        {
            _page = page;
        }

        private ILocator AmountCells => _page.Locator("tbody tr:not(.summary-row) td.number-cell");
        private ILocator SummaryValue => _page.Locator("tr.summary-row td.number-cell");

        public async Task GoToAsync()
        {
            await _page.GotoAsync(_url);
        }

        public async Task<decimal[]> GetInvoiceAmountsAsync()
        {
            int count = await AmountCells.CountAsync();
            decimal[] amounts = new decimal[count];

            for (int i = 0; i < count; i++)
            {
                string text = await AmountCells.Nth(i).InnerTextAsync();
                amounts[i] = decimal.Parse(text.Replace(" EUR", ""), CultureInfo.InvariantCulture);
            }

            return amounts;
        }

        public async Task<decimal> GetSummaryAmountAsync()
        {
            var text = await SummaryValue.InnerTextAsync();
            return decimal.Parse(text.Replace(" EUR", ""), CultureInfo.InvariantCulture);
        }

        public async Task<decimal> GetInvoice1634AmountAsync()
        {
            string text = await _page.InnerTextAsync("tbody tr:nth-child(2) td.number-cell");
            return decimal.Parse(text.Replace(" EUR", ""), CultureInfo.InvariantCulture);
        }
    }
}
