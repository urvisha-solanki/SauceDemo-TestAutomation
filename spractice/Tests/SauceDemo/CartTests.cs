using spractice.Base;
using spractice.Config;
using spractice.Pages;
using spractice.TestData;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Tests.SauceDemo
{
    internal class CartTests:BaseTest
    {
        private LoginPage _loginPage;
        private InventoryPage _inventoryPage;
        private CartPage _cartPage;

        [SetUp]
        public async Task CartTestSetup()
        {
            _loginPage = new LoginPage(Page);
            _inventoryPage = new InventoryPage(Page);
            _cartPage = new CartPage(Page);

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

            await _inventoryPage.AddProductToCartAsync(
                "#add-to-cart-sauce-labs-backpack"
            );

            await _inventoryPage.OpenCartAsync();
        }

        [Test]
        public async Task Cart_ShouldDisplayAddedProduct()
        {
            Assert.That(
                await _cartPage.GetCartProductCountAsync(),
                Is.EqualTo(1)
            );

            Assert.That(
                await Page.Locator(".inventory_item_name").InnerTextAsync(),
                Is.EqualTo("Sauce Labs Backpack")
            );
        }

        [Test]
        public async Task RemoveProduct_ShouldMakeCartEmpty()
        {
            await _cartPage.RemoveProductAsync(
                "#remove-sauce-labs-backpack"
            );

            Assert.That(
                await _cartPage.GetCartProductCountAsync(),
                Is.EqualTo(0)
            );
        }

        [Test]
        public async Task ContinueShopping_ShouldReturnToProductsPage()
        {
            await _cartPage.ContinueShoppingAsync();

            Assert.That(
                Page.Url,
                Does.Contain("/inventory.html")
            );
        }
    }
}
