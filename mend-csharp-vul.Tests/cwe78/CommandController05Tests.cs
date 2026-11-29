using mend_csharp_vul.cwe78;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace mend_csharp_vul.Tests.cwe78
{
    [TestFixture]
    public class CommandController05Tests
    {
        [Test]
        public void TestCommandController05()
        {
            var controller = new CommandController05();
            var mockHttpContext = new Mock<HttpContext>();
            var mockRequest = new Mock<HttpRequest>();

            mockRequest.Setup(r => r.Query["command"]).Returns("whoami");
            mockHttpContext.Setup(ctx => ctx.Request).Returns(mockRequest.Object);
            controller.ControllerContext = new ControllerContext()
            {
                HttpContext = mockHttpContext.Object
            };

            try
            {
                string command = mockRequest.Object.Query["command"].ToString() ?? string.Empty;
                var result = controller.Execute(command) as ObjectResult;

                Assert.IsNotNull(result, "Result should not be null");
                Assert.That(result?.StatusCode, Is.EqualTo(200), "Status code should be 200 OK");
                Assert.That(result?.Value, Is.EqualTo("{\"message\":\"Command executed\"}"), "Response message does not match expected value");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
                Assert.Fail("Error executing command");
            }
        }
    }
}
