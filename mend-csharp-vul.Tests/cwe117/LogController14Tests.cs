using mend_csharp_vul.cwe117;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace mend_csharp_vul.Tests.cwe117;

[TestFixture]
public class LogController14Tests
{
    
    [Test]
    public void LogAndCalculate_ValidInput_ReturnsOkResult()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<LogController14>>();
        var controller = new LogController14(loggerMock.Object);
        string input = "5";
        
        // Act
        var result = controller.LogAndCalculate(input);
        
        // Assert
        Assert.IsInstanceOf<OkObjectResult>(result.Result);
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((o, t) => string.Equals("Message 1: Received input: 5", o.ToString())),
                It.IsAny<Exception>(),
                ((Func<It.IsAnyType, Exception, string>)It.IsAny<object>())!),
            Times.Once);
    }
    
}
