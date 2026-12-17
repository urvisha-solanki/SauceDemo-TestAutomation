using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Helpers
{
    internal class TableHelper
    {
        private readonly IPage _page;

        public TableHelper(IPage page)
        {
            _page = page;
        }

        public async Task<int> GetRowCountAsync(string selector)
        {
            return await _page.Locator(selector).CountAsync();
        }

        public async Task<string> GetCellTextAsync(
            string rowSelector,
            int rowIndex,
            string cellSelector)
        {
            return await _page
                .Locator(rowSelector)
                .Nth(rowIndex)
                .Locator(cellSelector)
                .InnerTextAsync();
        }

        public async Task<bool> IsRowVisibleAsync(
            string selector,
            int rowIndex)
        {
            return await _page
                .Locator(selector)
                .Nth(rowIndex)
                .IsVisibleAsync();
        }
    }
}
