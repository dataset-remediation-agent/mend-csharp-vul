using mend_csharp_vul.cwe78;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace mend_csharp_vul.Tests.cwe78
{
    [TestFixture]
    public class CommandControllerTests
    {
        [Test]
        public void TestCommandController01()
        {
            var controller = new CommandController01();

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
                var result = controller.Execute(action);  
                Assert.That(result, Is.EqualTo(0));
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
                Assert.Fail("Error executing command");
            }
        }
    }
}
