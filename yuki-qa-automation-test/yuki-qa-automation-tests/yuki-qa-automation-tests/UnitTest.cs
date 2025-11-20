using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions; 
using NUnit.Framework;
using yuki_qa_automation_tests.Setup;
using yuki_qa_automation_tests.Pages;
using System.Text.RegularExpressions;

namespace yuki_qa_automation_tests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class WebsiteNavigationAndInvoiceValidationTests : PlaywrightSetup
    {
        private InvoicesPage _invoicesPage;
        private HomePage _homePage;
      
        // Requirements: Before each scenario, start with a fresh browser context and new page.
        [SetUp]
        public async Task Setup()
        {
            await InitializeAsync();
            _invoicesPage = new InvoicesPage(Page);
            _homePage = new HomePage(Page);
        }

        // Teardown: Clean after each scenario.
        [TearDown]
        public async Task TearDown()
        {
            await TearDownAsync();
        }

        // Scenario: Navigate through all main pages via menu
        // Roles: User, MainMenu
        // Objects/Locations: HomePage, InvoicesPage, PrivacyPage
        [Test]
        public async Task NavigateThroughAllMainPagesViaMenu()
        {
            // Given I am on the home page
            await Page.GotoAsync("https://localhost:5001");

            // When I navigate to Home page
            await _homePage.NavigateToHomeAsync();
            await Expect(Page).ToHaveTitleAsync(new Regex("Home"));

            // When I navigate to Invoices page
            await _homePage.NavigateToInvoicesAsync();
            await Expect(Page).ToHaveTitleAsync(new Regex("Invoices"));

            // When I navigate to Privacy page
            await _homePage.NavigateToPrivacyAsync();
            await Expect(Page).ToHaveTitleAsync(new Regex("Privacy"));          
        }

        // Scenario: Verify invoice summary matches total of individual rows
        // Role: Accountant/User
        // Objects: InvoicesPage
        [Test]
        public async Task InvoiceSummaryMatchesTotalOfRows()
        {
            // Given I navigate to the invoices page
            await _invoicesPage.GoToAsync();

            // When I get all invoice amounts
            var amounts = await _invoicesPage.GetInvoiceAmountsAsync();

            // And I get the summary amount
            var summary = await _invoicesPage.GetSummaryAmountAsync();

            for (int i = 0; i < amounts.Length; i++)
                TestContext.Progress.WriteLine($"Invoice {i + 1} amount: {amounts[i]:0.00} EUR");

            TestContext.Progress.WriteLine($"Summary amount: {summary:0.00} EUR");

            // Then the sum of invoices should match the summary
            Assert.AreEqual(amounts.Sum(), summary, "The sum of invoices should equal the summary total.");
        }

        // Scenario: Verify specific invoice amount
        // Role: Accountant/User
        // Object: InvoicesPage
        [Test]
        public async Task Invoice1634ShouldBeCorrectAmount()
        {
            // Given I navigate to the invoices page
            await _invoicesPage.GoToAsync();

            // When I get the amount for invoice "I634"
            string invoice = "I634";
            decimal amount = await _invoicesPage.GetInvoiceAmountByNumberAsync(invoice);

            // Then invoice "I634" amount should be 423.99
            Assert.AreEqual(423.99m, amount, $"Invoice {invoice} amount should be 423.99 EUR.");
        }
    }
}
