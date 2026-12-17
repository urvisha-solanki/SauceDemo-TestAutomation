using Microsoft.Playwright;
using spractice.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Pages
{
    public class CheckoutPage
    {
        private readonly IPage _page;
        private readonly ElementHelper _elementHelper;

        private const string FirstNameInput = "#first-name";
        private const string LastNameInput = "#last-name";
        private const string PostalCodeInput = "#postal-code";
        private const string ContinueButton = "#continue";
        private const string FinishButton = "#finish";
        private const string CancelButton = "#cancel";

        private const string ItemTotal = ".summary_subtotal_label";
        private const string Tax = ".summary_tax_label";
        private const string Total = ".summary_total_label";
        private const string CompleteHeader = ".complete-header";
        private const string ErrorMessage = ".error-message-container";

        public CheckoutPage(IPage page)
        {
            _page = page;
            _elementHelper = new ElementHelper(page);
        }

        public async Task FillCustomerDetailsAsync(
            string firstName,
            string lastName,
            string postalCode)
        {
            await _elementHelper.FillAsync(FirstNameInput, firstName);
            await _elementHelper.FillAsync(LastNameInput, lastName);
            await _elementHelper.FillAsync(PostalCodeInput, postalCode);
        }

        public async Task ContinueAsync()
        {
            await _elementHelper.ClickAsync(ContinueButton);
        }

        public async Task FinishOrderAsync()
        {
            await _elementHelper.ClickAsync(FinishButton);
        }

        public async Task CancelCheckoutAsync()
        {
            await _elementHelper.ClickAsync(CancelButton);
        }

        public async Task<string> GetItemTotalAsync()
        {
            return await _elementHelper.GetTextAsync(ItemTotal);
        }

        public async Task<string> GetTaxAsync()
        {
            return await _elementHelper.GetTextAsync(Tax);
        }

        public async Task<string> GetTotalAsync()
        {
            return await _elementHelper.GetTextAsync(Total);
        }

        public async Task<string> GetOrderConfirmationAsync()
        {
            return await _elementHelper.GetTextAsync(CompleteHeader);
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return await _elementHelper.GetTextAsync(ErrorMessage);
        }

        public async Task<bool> IsFinishButtonVisibleAsync()
        {
            return await _elementHelper.IsVisibleAsync(FinishButton);
        }
    }
}
