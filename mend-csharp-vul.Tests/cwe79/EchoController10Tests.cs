using System.Diagnostics;
using mend_csharp_vul.cwe79;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe79;

public class EchoController10Tests
{
    private EchoController10? _controller;

    [SetUp]
    public void Setup()
    {
        _controller = new EchoController10();
    }

    [Test]
    public void Echo_WithValidMessage_ReturnsContentResult()
    {
        // Arrange
        string validMessage = "/iframe/https://example.com";

        // Act
        Debug.Assert(_controller != null, nameof(_controller) + " != null");
        var result = _controller.Echo(validMessage);

        // Assert
        Assert.IsInstanceOf<ContentResult>(result);
        var contentResult = result as ContentResult;
        
        Assert.True( contentResult != null && contentResult.Content.Contains("<!doctype html>") );
        Assert.True( contentResult != null && contentResult.Content.Contains("<html style=\"width:100%; height:100%;\">") );
        Assert.True( contentResult != null && contentResult.Content.Contains("<body style=\"width:98%; height:98%;\">") );
        Assert.True( contentResult != null && contentResult.Content.Contains("<iframe src=\"/https://example.com\"") );
        Assert.True( contentResult != null && contentResult.Content.Contains("style=\"width:100%; height:100%;\">") );
        Assert.True( contentResult != null && contentResult.Content.Contains("</iframe>") );
        Assert.True( contentResult != null && contentResult.Content.Contains("</body>") );
        Assert.True( contentResult != null && contentResult.Content.Contains("</html>") );
       
    }
}
