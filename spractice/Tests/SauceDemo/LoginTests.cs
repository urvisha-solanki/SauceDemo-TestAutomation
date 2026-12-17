using spractice.Base;
using spractice.Config;
using spractice.Pages;
using spractice.TestData;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Tests.SauceDemo
{
    [TestFixture]
    public class LoginTests:BaseTest
    {
        private LoginPage _loginPage;

        [SetUp]
        public async Task LoginPageSetup()
        {
            _loginPage = new LoginPage(Page);

            await _loginPage.NavigateAsync(
                ConfigReader.Settings.BaseUrl
            );
        }

        [Test]
        public async Task ValidLogin_ShouldOpenProductsPage()
        {
            string username = TestDataReader.GetValue(
                "ValidLogin:Username"
            );

            string password = TestDataReader.GetValue(
                "ValidLogin:Password"
            );

            await _loginPage.LoginAsync(username, password);

            Assert.That(
                Page.Url,
                Does.Contain("/inventory.html")
            );

            Assert.That(
                await Page.Locator(".title").InnerTextAsync(),
                Is.EqualTo("Products")
            );
        }

        [Test]
        public async Task InvalidLogin_ShouldShowErrorMessage()
        {
            string username = TestDataReader.GetValue(
                "InvalidLogin:Username"
            );

            string password = TestDataReader.GetValue(
                "InvalidLogin:Password"
            );

            await _loginPage.LoginAsync(username, password);

            string errorMessage = await Page
                .Locator("[data-test='error']")
                .InnerTextAsync();

            Assert.That(
                errorMessage,
                Does.Contain("Username and password do not match")
            );
        }
    }
}
