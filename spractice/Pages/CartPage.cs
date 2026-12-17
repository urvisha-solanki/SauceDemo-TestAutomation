using Microsoft.Playwright;
using spractice.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Pages
{
    public class CartPage
    {
        private readonly IPage _page;
        private readonly ElementHelper _elementHelper;

        private const string CartItems = ".cart_item";
        private const string CheckoutButton = "#checkout";
        private const string ContinueShoppingButton = "#continue-shopping";
        private const string CartTitle = ".title";

        public CartPage(IPage page)
        {
            _page = page;
            _elementHelper = new ElementHelper(page);
        }

        public async Task<string> GetPageTitleAsync()
        {
            return await _elementHelper.GetTextAsync(CartTitle);
        }

        public async Task<int> GetCartProductCountAsync()
        {
            return await _page.Locator(CartItems).CountAsync();
        }

        public async Task RemoveProductAsync(string removeButtonId)
        {
            await _elementHelper.ClickAsync(removeButtonId);
        }

        public async Task ContinueShoppingAsync()
        {
            await _elementHelper.ClickAsync(ContinueShoppingButton);
        }

        public async Task OpenCheckoutAsync()
        {
            await _elementHelper.ClickAsync(CheckoutButton);
        }

        public async Task<bool> IsCheckoutButtonVisibleAsync()
        {
            return await _elementHelper.IsVisibleAsync(CheckoutButton);
        }
    }
}
