using System.Net;
using System.Text.Json;
using NUnit.Framework;

namespace ApiAutomationTests
{
    [TestFixture]
    public class ProductSearchApiTests
    {
        private HttpClient _client;
        private const string BaseUrl = "https://automationexercise.com";

        [SetUp]
        public void Setup()
        {
            _client = new HttpClient();
        }

        [TearDown]
        public void TearDown()
        {
            _client.Dispose();
        }

        [Test]
        public async Task SearchProduct_ValidSearchTerm_Returns200AndMatchingProducts()
        {
            // Arrange
            var formData = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("search_product", "Blue Top")
            });

            // Act
            HttpResponseMessage response = await _client.PostAsync(BaseUrl, formData);
            string responseBody = await response.Content.ReadAsStringAsync();

            // Assert HTTP Status
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            // Parse and Assert JSON Payload
            using JsonDocument doc = JsonDocument.Parse(responseBody);
            JsonElement root = doc.RootElement;

            Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(200));
            Assert.That(root.TryGetProperty("products", out JsonElement products), Is.True);
            Assert.That(products.GetArrayLength(), Is.GreaterThan(0), "Expected at least one matching product.");

            string firstProductName = products[0].GetProperty("name").GetString() ?? string.Empty;
            Assert.That(firstProductName, Does.Contain("Blue Top").IgnoreCase);
        }

        [Test]
        public async Task SearchProduct_MissingSearchParameter_Returns400BadRequest()
        {
            // Arrange (Empty form data without 'search_product')
            var emptyFormData = new FormUrlEncodedContent(Array.Empty<KeyValuePair<string, string>>());

            // Act
            HttpResponseMessage response = await _client.PostAsync(BaseUrl, emptyFormData);
            string responseBody = await response.Content.ReadAsStringAsync();

            // Parse and Assert API-level 400 response
            using JsonDocument doc = JsonDocument.Parse(responseBody);
            JsonElement root = doc.RootElement;

            Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(400));
            Assert.That(root.GetProperty("message").GetString(), 
                Is.EqualTo("Bad request, search_product parameter is missing in POST request."));
        }
    }
}