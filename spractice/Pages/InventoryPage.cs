using Microsoft.Playwright;
using spractice.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Pages
{
 public class InventoryPage
    {
        private readonly IPage _page;
        private readonly ElementHelper _elementHelper;

        private const string ProductItems = ".inventory_item";
        private const string ProductTitle = ".title";
        private const string CartLink = ".shopping_cart_link";
        private const string CartBadge = ".shopping_cart_badge";
        private const string SortDropdown = ".product_sort_container";

        public InventoryPage(IPage page)
        {
            _page = page;
            _elementHelper = new ElementHelper(page);
        }

        public async Task<string> GetPageTitleAsync()
        {
            return await _elementHelper.GetTextAsync(ProductTitle);
        }

        public async Task<int> GetProductCountAsync()
        {
            return await _page.Locator(ProductItems).CountAsync();
        }

        public async Task AddProductToCartAsync(string productButtonId)
        {
            await _elementHelper.ClickAsync(productButtonId);
        }

        public async Task<string> GetCartCountAsync()
        {
            return await _elementHelper.GetTextAsync(CartBadge);
        }

        public async Task OpenCartAsync()
        {
            await _elementHelper.ClickAsync(CartLink);
        }

        public async Task SortProductsAsync(string sortOption)
        {
            await _page.Locator(SortDropdown).SelectOptionAsync(sortOption);
        }

        public async Task<bool> IsCartBadgeVisibleAsync()
        {
            return await _elementHelper.IsVisibleAsync(CartBadge);
        }
    }
}
