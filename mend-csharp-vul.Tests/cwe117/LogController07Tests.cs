using mend_csharp_vul.cwe117;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace mend_csharp_vul.Tests.cwe117;

[TestFixture]
public class LogController07Tests
{
    
    [Test]
    public void LogAndCalculate_ValidInput_ReturnsOkResult()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<LogController07>>();
        var controller = new LogController07(loggerMock.Object);
        string[] input = {"1", "2", "5"};
        
        // Act
        var result = controller.LogAndCalculate(input);
        
        // Assert
        Assert.IsInstanceOf<OkObjectResult>(result.Result);
        loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((o, t) => string.Equals("Received input: 5", o.ToString())),
                It.IsAny<Exception>(),
                ((Func<It.IsAnyType, Exception, string>)It.IsAny<object>())!),
            Times.Once);
    }
    
}
