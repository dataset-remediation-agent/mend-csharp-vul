using mend_csharp_vul.cwe78;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace mend_csharp_vul.Tests.cwe78
{
    [TestFixture]
    public class CommandController09Tests
    {
        [Test]
        public void TestCommandController09()
        {
            var controller = new CommandController09();
            var mockHttpContext = new Mock<HttpContext>();
            var mockRequest = new Mock<HttpRequest>();

            mockRequest.Setup(r => r.Query["command"]).Returns("whoami");
            mockHttpContext.Setup(ctx => ctx.Request).Returns(mockRequest.Object);
            controller.ControllerContext = new ControllerContext()
            {
                HttpContext = mockHttpContext.Object
            };

            string command = mockRequest.Object.Query["command"].ToString() ?? string.Empty;
            var result = controller.Execute(command) as ObjectResult;

            Assert.IsNotNull(result, "Result should not be null");
            Assert.That(result?.StatusCode, Is.EqualTo(200), "Status code should be 200 OK");
            Assert.That(result?.Value, Is.EqualTo("{\"message\":\"Command executed\"}"), "Response message does not match expected value");
        }

        [Test]
        public void TestCommandController09_NoCommand()
        {
            var controller = new CommandController09();
            var mockHttpContext = new Mock<HttpContext>();
            var mockRequest = new Mock<HttpRequest>();

            mockRequest.Setup(r => r.Query["command"]).Returns(string.Empty);
            mockHttpContext.Setup(ctx => ctx.Request).Returns(mockRequest.Object);
            controller.ControllerContext = new ControllerContext()
            {
                HttpContext = mockHttpContext.Object
            };

            string command = mockRequest.Object.Query["command"].ToString() ?? string.Empty;
            var result = controller.Execute(command) as ObjectResult;

            Assert.IsNotNull(result, "Result should not be null");
            Assert.That(result?.StatusCode, Is.EqualTo(400), "Status code should be 400 BadRequest");
            Assert.That(result?.Value, Is.EqualTo("{\"error\":\"No command specified\"}"), "Response message does not match expected value");
        }
    }
}
