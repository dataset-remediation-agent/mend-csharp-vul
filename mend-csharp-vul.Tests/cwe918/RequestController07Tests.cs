using System.Net;
using mend_csharp_vul.cwe918;

namespace mend_csharp_vul.Tests.cwe918
{
    [TestFixture]
    public class RequestController07Tests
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

            var controller = new RequestController07();

            // Act
            string result = controller.Fetch("https://api.example.com/test");

            // Assert
            Assert.That(result, Is.EqualTo("expected content"));
        }

        [Test]
        public void TestFetch_InvalidUrl()
        {
            var controller = new RequestController07();
            string invalidUrl = "http://invalid-url-that-does-not-exist";

            Assert.That(() => controller.Fetch(invalidUrl), Throws.Exception);

        }
    }
}
