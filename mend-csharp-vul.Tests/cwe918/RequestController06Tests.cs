using System.Net;
using mend_csharp_vul.cwe918;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe918
{
    [TestFixture]
    public class RequestController06Tests
    {
        [Test]
        public void TestFetch_Success()
        {
            // Arrange: create a map from URL to expected response content.
            var urlToResponse = new Dictionary<string, string>
            {
                { "https://api.example.com/test", "expected content" }
            };

            // Register a fake WebRequest creator for the "fake" scheme.
            // This forces WebRequest.Create("api.example.com://test") to use our fake implementation.
            WebRequest.RegisterPrefix("https://api.example.com", new FakeWebRequestCreator(urlToResponse));

            var controller = new RequestController06();

            // Act
            IActionResult result = controller.Fetch("https://api.example.com/test");

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>(), "The result should be an OkObjectResult.");
        }

        [Test]
        public void TestFetch_EmptyUrl()
        {
            var controller = new RequestController06();
            string emptyUrl = string.Empty;

            var result = controller.Fetch(emptyUrl) as BadRequestObjectResult;

            Assert.That(result, Is.Not.Null, "The result should not be null.");
            Assert.That(result.StatusCode, Is.EqualTo(400),
                "The status code should be 400 (Bad Request).");
            Assert.That(result.Value, Is.Not.Null, "The result value should not be null.");

            var errorProperty = result.Value.GetType().GetProperty("error");
            Assert.That(errorProperty, Is.Not.Null,
                "The 'error' property should exist in the result value.");
            var errorValue = errorProperty.GetValue(result.Value) as string;
            Assert.That(errorValue, Is.EqualTo("No URL provided"),
                "The error message should be 'No URL provided'.");
        }

        [Test]
        public void TestFetch_InvalidUrl()
        {
            var controller = new RequestController06();
            string invalidUrl = "http://invalid-url-that-does-not-exist";

            var result = controller.Fetch(invalidUrl) as ObjectResult;

            Assert.That(result, Is.Not.Null, "The result should not be null.");
            Assert.That(result.StatusCode, Is.Not.EqualTo(200),
                "The status code should be 500 (Internal Server Error).");
            Assert.That(result.Value, Is.Not.Null, "The result value should not be null.");
        }
    }
}
