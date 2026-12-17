using spractice.Base;
using spractice.Config;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Tests.ElementPractice
{
    [TestFixture]
    public class ButtonTests: BaseTest
    {
        [SetUp]
        public async Task Setup()
        {
            await Page.GotoAsync(
                ConfigReader.Settings.BaseUrl
            );
        }

        [Test]
        public async Task LoginButton_ShouldBeVisible()
        {
            bool isVisible = await Page
                .Locator("#login-button")
                .IsVisibleAsync();

            Assert.That(isVisible, Is.True);
        }

        [Test]
        public async Task LoginButton_ShouldBeEnabled()
        {
            bool isEnabled = await Page
                .Locator("#login-button")
                .IsEnabledAsync();

            Assert.That(isEnabled, Is.True);
        }

        [Test]
        public async Task LoginButton_ShouldNavigateToProductsPage()
        {
            await Page.Locator("#user-name")
                .FillAsync("standard_user");

            await Page.Locator("#password")
                .FillAsync("secret_sauce");

            await Page.Locator("#login-button").ClickAsync();

            Assert.That(
                Page.Url,
                Does.Contain("/inventory.html")
            );
        }
    }
}
