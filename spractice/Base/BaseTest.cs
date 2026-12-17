using Microsoft.Playwright;
using spractice.Config;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Base
{
    public class BaseTest
    {
        protected IPlaywright Playwright;
        protected IBrowser Browser;
        protected IBrowserContext Context;
        protected IPage Page;
        [OneTimeSetUp]
        public async Task OneTimeSetUp()
        {
            Playwright = await Microsoft.Playwright.Playwright.CreateAsync();

            Browser = await Playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = ConfigReader.Settings.Browser.Headless,
                    SlowMo = ConfigReader.Settings.Browser.SlowMo
                });
        }
        [SetUp]
        public async Task SetUp()
        {
            Context = await Browser.NewContextAsync();

            Page = await Context.NewPageAsync();

            Page.SetDefaultTimeout(ConfigReader.Settings.Timeout);
        }

        [TearDown]
        public async Task TearDown()
        {
            await Context.CloseAsync();
        }

        [OneTimeTearDown]
        public async Task OneTimeTearDown()
        {
            await Browser.CloseAsync();
            Playwright.Dispose();
        }


    }

}
