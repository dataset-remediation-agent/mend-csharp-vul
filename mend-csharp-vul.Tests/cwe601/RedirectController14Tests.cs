using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using mend_csharp_vul.cwe601;
using mend_csharp_vul.Tests.mocks;

namespace mend_csharp_vul.Tests.cwe601
{
    public class RedirectController14Tests
    {
        private RedirectController14? _controller;

        [SetUp]
        public void Setup()
        {
            _controller = new RedirectController14();
            _controller.Url = UrlHelperMockUtility.CreateUrlHelperMock();
        }

        [Test]
        public void RedirectToUrl_WithValidUrl_ReturnsRedirectResult()
        {
            // Arrange
            string validUrl = "/Views/Default/Index.html?search=true";

            // Act
            Debug.Assert(_controller != null, nameof(_controller) + " != null");
            var result = _controller.RedirectToUrl(validUrl, "Guy");

            // Assert
            Assert.IsInstanceOf<RedirectResult>(result);
            var redirectResult = result as RedirectResult;
            Debug.Assert(redirectResult != null, nameof(redirectResult) + " != null");
            Assert.That(redirectResult.Url, Is.EqualTo("/Views/Default/Index.html?user=Guy"));
        }

        [Test]
        public void RedirectToUrl_WithEmptyUrl_ReturnsBadRequest()
        {
            // Arrange
            string emptyUrl = "";

            // Act
            Debug.Assert(_controller != null, nameof(_controller) + " != null");
            var result = _controller.RedirectToUrl(emptyUrl, "Guy");

            // Assert
            Assert.IsInstanceOf<BadRequestObjectResult>(result);
        }
    }
}
