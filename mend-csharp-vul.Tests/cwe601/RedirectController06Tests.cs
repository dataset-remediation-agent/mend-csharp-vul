using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using mend_csharp_vul.cwe601;
using mend_csharp_vul.Tests.mocks;

namespace mend_csharp_vul.Tests.cwe601
{
    public class RedirectController06Tests
    {
        private RedirectController06? _controller;

        [SetUp]
        public void Setup()
        {
            _controller = new RedirectController06();
            _controller.Url = UrlHelperMockUtility.CreateUrlHelperMock();
        }

        [Test]
        public void RedirectToUrl_WithValidUrl_ReturnsRedirectResult()
        {
            // Arrange
            string validUrl = "/Views/Default/Index.html?user=Guy";

            // Act
            Debug.Assert(_controller != null, nameof(_controller) + " != null");
            var result = _controller.RedirectToUrl(validUrl);

            // Assert
            Assert.IsInstanceOf<RedirectResult>(result);
            var redirectResult = result as RedirectResult;
            Debug.Assert(redirectResult != null, nameof(redirectResult) + " != null");
            Assert.That(redirectResult.Url, Is.EqualTo("/Views/Default/Index.html"));
        }

        [Test]
        public void RedirectToUrl_WithEmptyUrl_ReturnsBadRequest()
        {
            // Arrange
            string emptyUrl = "";

            // Act
            Debug.Assert(_controller != null, nameof(_controller) + " != null");
            var result = _controller.RedirectToUrl(emptyUrl);

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(result);
        }
    }
}
