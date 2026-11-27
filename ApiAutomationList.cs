using System.Net;
using System.Text.Json;
using NUnit.Framework;

namespace ApiAutomationTests
{
    [TestFixture]
    public class ProductListApiTests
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
        public async Task GetAllProductsList_ValidRequest_Returns200AndProductArray()
        {
            // Act
            HttpResponseMessage response = await _client.GetAsync(BaseUrl);
            string responseBody = await response.Content.ReadAsStringAsync();

            // Assert HTTP Status
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            // Parse and Assert JSON Payload
            using JsonDocument doc = JsonDocument.Parse(responseBody);
            JsonElement root = doc.RootElement;

            Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(200));
            Assert.That(root.TryGetProperty("products", out JsonElement products), Is.True);
            Assert.That(products.GetArrayLength(), Is.GreaterThan(0), "Products list should not be empty.");
        }

        [Test]
        public async Task PostToProductsList_UnsupportedMethod_Returns405Error()
        {
            // Act (POST is not supported on /api/productsList)
            HttpResponseMessage response = await _client.PostAsync(BaseUrl, null);
            string responseBody = await response.Content.ReadAsStringAsync();

            // Parse and Assert API-level 405 response
            using JsonDocument doc = JsonDocument.Parse(responseBody);
            JsonElement root = doc.RootElement;

            Assert.That(root.GetProperty("responseCode").GetInt32(), Is.EqualTo(405));
            Assert.That(root.GetProperty("message").GetString(), Is.EqualTo("This request method is not supported."));
        }
    }
}