using spractice.Base;
using spractice.Config;
using System;
using System.Collections.Generic;
using System.Text;

namespace spractice.Tests.ElementPractice { 
 [TestFixture]
public class DropdownTests:BaseTest
    {
    [SetUp]
    public async Task Setup()
    {
        await Page.GotoAsync(
            ConfigReader.Settings.BaseUrl
        );

        await Page.Locator("#user-name")
            .FillAsync("standard_user");

        await Page.Locator("#password")
            .FillAsync("secret_sauce");

        await Page.Locator("#login-button").ClickAsync();
    }

    [Test]
    public async Task SortDropdown_ShouldBeVisible()
    {
        bool isVisible = await Page
            .Locator(".product_sort_container")
            .IsVisibleAsync();

        Assert.That(isVisible, Is.True);
    }

    [Test]
    public async Task SortDropdown_ShouldSortPriceLowToHigh()
    {
        await Page.Locator(".product_sort_container")
            .SelectOptionAsync("lohi");

        string selectedValue = await Page
            .Locator(".product_sort_container")
            .InputValueAsync();

        Assert.That(
            selectedValue,
            Is.EqualTo("lohi")
        );
    }

    [Test]
    public async Task SortDropdown_ShouldSortPriceHighToLow()
    {
        await Page.Locator(".product_sort_container")
            .SelectOptionAsync("hilo");

        string selectedValue = await Page
            .Locator(".product_sort_container")
            .InputValueAsync();

        Assert.That(
            selectedValue,
            Is.EqualTo("hilo")
        );
    }
}
}
