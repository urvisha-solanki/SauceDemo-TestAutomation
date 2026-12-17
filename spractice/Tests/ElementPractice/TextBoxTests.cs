using spractice.Base;
using spractice.Config;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Tests.ElementPractice
{
   public class TextBoxTests:BaseTest
    {
        [SetUp]
        public async Task Setup()
        {
            await Page.GotoAsync(
                ConfigReader.Settings.BaseUrl
            );
        }

        [Test]
        public async Task UsernameTextBox_ShouldAcceptInput()
        {
            await Page.Locator("#user-name")
                .FillAsync("standard_user");

            string actualValue = await Page
                .Locator("#user-name")
                .InputValueAsync();

            Assert.That(
                actualValue,
                Is.EqualTo("standard_user")
            );
        }

        [Test]
        public async Task PasswordTextBox_ShouldAcceptInput()
        {
            await Page.Locator("#password")
                .FillAsync("secret_sauce");

            string actualValue = await Page
                .Locator("#password")
                .InputValueAsync();

            Assert.That(
                actualValue,
                Is.EqualTo("secret_sauce")
            );
        }

        [Test]
        public async Task UsernameTextBox_ShouldClearInput()
        {
            await Page.Locator("#user-name")
                .FillAsync("standard_user");

            await Page.Locator("#user-name")
                .ClearAsync();

            string actualValue = await Page
                .Locator("#user-name")
                .InputValueAsync();

            Assert.That(
                actualValue,
                Is.Empty
            );
        }
    }
}
