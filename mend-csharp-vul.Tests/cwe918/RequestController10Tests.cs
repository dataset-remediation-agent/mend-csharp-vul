using System.Net;
using mend_csharp_vul.cwe918;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe918
{
    [TestFixture]
    public class RequestController10Tests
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

            var controller = new RequestController10();

            // Act
            IActionResult result = controller.Fetch("https://api.example.com/test");

            // Assert
            Assert.That(result, Is.InstanceOf<OkObjectResult>(), "The result should be an OkObjectResult.");
        }

    }
}
