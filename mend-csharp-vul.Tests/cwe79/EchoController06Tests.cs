using System.Diagnostics;
using mend_csharp_vul.cwe79;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe79;

public class EchoController06Tests
{
    private EchoController06? _controller;
    
    [SetUp]
    public void Setup()
    {
        _controller = new EchoController06();
    }
    
    [Test]
    public void Echo_WithValidMessage_ReturnsContentResult()
    {
        // Arrange
        string validMessage = "Hello, World!";
        
        // Act
        Debug.Assert(_controller != null, nameof(_controller) + " != null");
        var result = _controller.Echo(validMessage);
        
        // Assert
        Assert.IsInstanceOf<ContentResult>(result);
        var contentResult = result as ContentResult;
        Debug.Assert(contentResult != null, nameof(contentResult) + " != null");
        Assert.That(contentResult.Content, Is.EqualTo($"<html><body><h1>Message:</h1><p>{validMessage}</p></body></html>"));
    }
}
