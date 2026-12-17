using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Helpers
{
    public class ElementHelper
    {
        private readonly IPage _page;

        public ElementHelper(IPage page)
        {
            _page = page;
        }

        public async Task ClickAsync(string selector)
        {
            await _page.Locator(selector).ClickAsync();
        }

        public async Task FillAsync(string selector, string value)
        {
            await _page.Locator(selector).FillAsync(value);
        }
        public async Task<string> GetTextAsync(string selector)
        {
            return await _page.Locator(selector).InnerTextAsync();
        }

        public async Task<bool> IsVisibleAsync(string selector)
        {
            return await _page.Locator(selector).IsVisibleAsync();
        }

        public async Task<bool> IsEnabledAsync(string selector)
        {
            return await _page.Locator(selector).IsEnabledAsync();
        }

        public async Task ClearAsync(string selector)
        {
            await _page.Locator(selector).ClearAsync();
        }

    }
}
