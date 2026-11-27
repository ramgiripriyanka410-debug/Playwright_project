using System;

using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AutomationAssessment;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class CartTests : PageTest
{
    [Test]
    public async Task SearchAndAddProductToCart()
    {
        // 1. Navigate to Automation Exercise
        await Page.GotoAsync("https://www.automationexercise.com/", new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });

        // 2. Go to the Products page
        await Page.Locator("a[href='/products']").ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(".*products"));

        // 3. Search for a product ("Blue Top")
        await Page.Locator("#search_product").FillAsync("Blue Top");
        await Page.Locator("#submit_search").ClickAsync();

        // 4. Add the product to the cart
        var productWrapper = Page.Locator(".single-products").First;
        await productWrapper.HoverAsync();
        await productWrapper.Locator(".overlay-content a.add-to-cart").ClickAsync();

        // 5. Wait for the confirmation modal, then open the cart from it
        var cartModal = Page.Locator("#cartModal");
        await Expect(cartModal).ToBeVisibleAsync();
        await cartModal.Locator("a[href='/view_cart']").ClickAsync();

        // 6. Verify cart contents through UI assertions
        var cartRow = Page.Locator("#cart_info_table tbody tr").First;
        await Expect(cartRow).ToBeVisibleAsync();
        await Expect(cartRow.Locator(".cart_description h4 a")).ToHaveTextAsync("Blue Top");
        await Expect(cartRow.Locator(".cart_quantity button")).ToHaveTextAsync("1");
    }
}