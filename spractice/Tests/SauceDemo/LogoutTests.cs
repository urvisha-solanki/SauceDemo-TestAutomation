using spractice.Base;
using spractice.Config;
using spractice.Pages;
using spractice.TestData;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Tests.SauceDemo
{
    public class LogoutTests : BaseTest
    {
        private LoginPage _loginPage;

        [SetUp]
        public async Task LogoutTestSetup()
        {
            _loginPage = new LoginPage(Page);

            await _loginPage.NavigateAsync(
                ConfigReader.Settings.BaseUrl
            );

            string username = TestDataReader.GetValue(
                "ValidLogin:Username"
            );

            string password = TestDataReader.GetValue(
                "ValidLogin:Password"
            );

            await _loginPage.LoginAsync(username, password);
        }

        [Test]
        public async Task Logout_ShouldReturnToLoginPage()
        {
            await Page.Locator("#react-burger-menu-btn").ClickAsync();

            await Page.Locator("#logout_sidebar_link").ClickAsync();

            Assert.That(
                Page.Url,
                Does.Contain("saucedemo.com")
            );

            Assert.That(
                await Page.Locator("#login-button").IsVisibleAsync(),
                Is.True
            );
        }
    }
}
