using System.Threading.Tasks;     // For Task
using Microsoft.Playwright;       // For Playwright interfaces
using NUnit.Framework;            // For NUnit attributes like [OneTimeSetUp]
using System;
using Microsoft.Extensions.Configuration;

namespace yuki_qa_automation_tests.Setup
{
    public class PlaywrightSetup
    {
        private static IPlaywright _playwright;
        private static IBrowser _browser;
        private IBrowserContext _context;
        public IPage Page { get; private set; }
        public static IConfiguration Configuration { get; private set; }

        [OneTimeSetUp]
        //Creates Playwright instance and launches the browser.
        public async Task GlobalSetup()
        {
            // TestContext.Progress.WriteLine("OPENS NEW BROWSER");
            // Load configuration once from appsettings.json
            // Make sure appsettings.json is copied to output directory

            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory) 
                .AddJsonFile(".config/appsettings.json", optional: false, reloadOnChange: true);
        
            Configuration = builder.Build();
            Console.WriteLine("Configuration loaded");

            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true
            });      
        }

        //Fresh browser context and page per test for isolation.
        public async Task InitializeAsync()
        {
            //TestContext.Progress.WriteLine("OPENS NEW CONTEXT AND PAGE");
            _context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                IgnoreHTTPSErrors = true
            });
            Page = await _context.NewPageAsync();      
        }

        //Context/page cleanup after each test.
        public async Task TearDownAsync()
        {
            //TestContext.Progress.WriteLine("TEARS DOWN PAGE/CONTEXT");
            if (_context != null)
            {
                await _context.CloseAsync();
            }
        }

        //Browser shutdown after all tests complete.
        [OneTimeTearDown]
        public async Task GlobalTeardown()
        {
           //TestContext.Progress.WriteLine("TEARS DOWN BROWSER");
            await _browser.CloseAsync();
            _playwright.Dispose();
        }
        
    }   
}
