using mend_csharp_vul.cwe78;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace mend_csharp_vul.Tests.cwe78
{
    [TestFixture]
    public class CommandControllerTests02
    {
        [Test]
        public void TestCommandController02()
        {
            var controller = new CommandController02();

            var mockHttpContext = new Mock<HttpContext>();
            var mockRequest = new Mock<HttpRequest>();

            mockRequest.Setup(r => r.Query["action"]).Returns("whoami");
            mockHttpContext.Setup(ctx => ctx.Request).Returns(mockRequest.Object);

            controller.ControllerContext = new ControllerContext()
            {
                HttpContext = mockHttpContext.Object
            };

            try
            {
                string action = mockRequest.Object.Query["action"].ToString() ?? string.Empty;
                var result = controller.Execute(action) as OkObjectResult;

                Assert.IsNotNull(result, "Response should not be null");
                Assert.That(result?.StatusCode, Is.EqualTo(200), "Status code should be 200 OK");

                string expectedResponse = "{\"message\":\"Command executed\"}";
                Assert.That(result.Value, Is.EqualTo(expectedResponse), "Response body does not match");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
                Assert.Fail("Error executing command");
            }
        }
    }
}
