using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using mend_csharp_vul.cwe601;
using mend_csharp_vul.Tests.mocks;

namespace mend_csharp_vul.Tests.cwe601
{
    public class RedirectController04Tests
    {
        [Test]
        public void RedirectToLocalUrl_ValidLocalPath_RedirectsSuccessfully()
        {
            // Arrange
            var controller = new RedirectController04
            {
                ControllerContext = new ControllerContext()
            };
            controller.Url = UrlHelperMockUtility.CreateUrlHelperMock();

            controller.ControllerContext.HttpContext = new DefaultHttpContext();
            controller.ControllerContext.HttpContext.Request.Scheme = "http";
            controller.ControllerContext.HttpContext.Request.Host = new HostString("localhost");

            string localPath = "/home/index";

            // Act
            var result = controller.RedirectToLocalUrl(localPath);

            // Assert
            Assert.IsInstanceOf<RedirectResult>(result);
            Assert.That(((result as RedirectResult)!).Url, Is.EqualTo("http://localhost/home/index?inabox=1&mraid=1"));
        }
    }
}
