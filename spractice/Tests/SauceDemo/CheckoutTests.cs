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
    public class CheckoutTests:BaseTest
    {
        private LoginPage _loginPage;
        private InventoryPage _inventoryPage;
        private CartPage _cartPage;
        private CheckoutPage _checkoutPage;

        [SetUp]
        public async Task CheckoutTestSetup()
        {
            _loginPage = new LoginPage(Page);
            _inventoryPage = new InventoryPage(Page);
            _cartPage = new CartPage(Page);
            _checkoutPage = new CheckoutPage(Page);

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

            await _cartPage.OpenCheckoutAsync();
        }

        [Test]
        public async Task CheckoutWithValidDetails_ShouldShowOrderOverview()
        {
            await _checkoutPage.FillCustomerDetailsAsync(
                "John",
                "Smith",
                "380001"
            );

            await _checkoutPage.ContinueAsync();

            Assert.That(
                Page.Url,
                Does.Contain("/checkout-step-two.html")
            );

            Assert.That(
                await _checkoutPage.GetTotalAsync(),
                Does.Contain("Total:")
            );
        }

        [Test]
        public async Task CheckoutWithBlankDetails_ShouldShowError()
        {
            await _checkoutPage.ContinueAsync();

            string errorMessage =
                await _checkoutPage.GetErrorMessageAsync();

            Assert.That(
                errorMessage,
                Does.Contain("First Name is required")
            );
        }

        [Test]
        public async Task FinishOrder_ShouldShowConfirmation()
        {
            await _checkoutPage.FillCustomerDetailsAsync(
                "John",
                "Smith",
                "380001"
            );

            await _checkoutPage.ContinueAsync();

            await _checkoutPage.FinishOrderAsync();

            Assert.That(
                await _checkoutPage.GetOrderConfirmationAsync(),
                Is.EqualTo("Thank you for your order!")
            );
        }
    }
}
