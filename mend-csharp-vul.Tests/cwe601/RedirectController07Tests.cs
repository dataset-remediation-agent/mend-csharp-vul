using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using mend_csharp_vul.cwe601;
using mend_csharp_vul.Tests.mocks;

namespace mend_csharp_vul.Tests.cwe601
{
    public class RedirectController07Tests
    {
        private RedirectController07? _controller;

        [SetUp]
        public void Setup()
        {
            _controller = new RedirectController07();
            _controller.Url = UrlHelperMockUtility.CreateUrlHelperMock();
        }

        [Test]
        public void RedirectToUrl_ReturnsRedirectResult()
        {
            // Arrange
            string validUrl = "/Views/Default/Index.html";

            // Act
            Debug.Assert(_controller != null, nameof(_controller) + " != null");
            var result = _controller.RedirectToUrl(validUrl);

            // Assert
            Assert.IsInstanceOf<RedirectResult>(result);
            var redirectResult = result as RedirectResult;
            Debug.Assert(redirectResult != null, nameof(redirectResult) + " != null");
            Assert.That(redirectResult.Url, Is.EqualTo("/Views/Default/Index.html?param1=1&param2=2&param3=3"));
        }
    }
}
