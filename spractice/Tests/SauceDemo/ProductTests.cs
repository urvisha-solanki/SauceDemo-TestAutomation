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
    public class ProductTests:BaseTest
    {
        private LoginPage _loginPage;
        private InventoryPage _inventoryPage;

        [SetUp]
        public async Task ProductTestSetup()
        {
            _loginPage = new LoginPage(Page);
            _inventoryPage = new InventoryPage(Page);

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
        public async Task Products_ShouldBeDisplayed()
        {
            Assert.That(
                await _inventoryPage.GetPageTitleAsync(),
                Is.EqualTo("Products")
            );

            Assert.That(
                await _inventoryPage.GetProductCountAsync(),
                Is.GreaterThan(0)
            );
        }

        [Test]
        public async Task AddProductToCart_ShouldIncreaseCartCount()
        {
            await _inventoryPage.AddProductToCartAsync(
                "#add-to-cart-sauce-labs-backpack"
            );

            Assert.That(
                await _inventoryPage.GetCartCountAsync(),
                Is.EqualTo("1")
            );
        }

        [Test]
        public async Task SortProductsByPriceLowToHigh()
        {
            await _inventoryPage.SortProductsAsync("lohi");

            string firstProductPrice = await Page
                .Locator(".inventory_item_price")
                .First
                .InnerTextAsync();

            Assert.That(
                firstProductPrice,
                Is.EqualTo("$7.99")
            );
        }
    }
}
