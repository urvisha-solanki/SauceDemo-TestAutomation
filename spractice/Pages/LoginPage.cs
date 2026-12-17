using Microsoft.Playwright;
using spractice.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Pages
{
    public class LoginPage
    {
        private readonly ElementHelper _elementHelper;
        private readonly IPage _page;


        private const string UsernameInput = "#user-name";
        private const string PasswordInput = "#password";
        private const string LoginButton = "#login-button";

        public LoginPage(IPage page)
        {
            _page = page;
            _elementHelper = new ElementHelper(page);
        }

        public async Task NavigateAsync(string baseUrl)
        {
        await _page.GotoAsync(baseUrl);
        }

        public async Task LoginAsync(string username, string password)
        {
            await _elementHelper.FillAsync(UsernameInput, username);
            await _elementHelper.FillAsync(PasswordInput, password);
            await _elementHelper.ClickAsync(LoginButton);
        }
    }
}
