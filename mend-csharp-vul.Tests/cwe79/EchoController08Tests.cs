using System.Diagnostics;
using mend_csharp_vul.cwe79;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe79;

public class EchoController08Tests
{
    private EchoController08? _controller;
    
    [SetUp]
    public void Setup()
    {
        _controller = new EchoController08();
    }
    
    [Test]
    public void Echo_WithValidMessage_ReturnsContentResult()
    {
        // Arrange
        string username = "Alex";
        
        // Act
        Debug.Assert(_controller != null, nameof(_controller) + " != null");
        var result = _controller.Echo(username);
        
        // Assert
        Assert.IsInstanceOf<ContentResult>(result);
        var contentResult = result as ContentResult;
        Debug.Assert(contentResult != null, nameof(contentResult) + " != null");
        Assert.That(contentResult.Content, Is.EqualTo($"<html><body><h1>Message:</h1><p>{username}</p></body></html>"));
    }
}
