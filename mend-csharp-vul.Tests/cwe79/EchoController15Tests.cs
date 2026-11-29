using System.Diagnostics;
using mend_csharp_vul.cwe79;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe79;

public class EchoController15Tests
{
    private EchoController15? _controller;
    
    [SetUp]
    public void Setup()
    {
        _controller = new EchoController15();
    }
    
    [Test]
    public void Echo_WithValidMessage_ReturnsContentResult()
    {
        // Arrange
        Profile profile = new Profile();
        profile.FirstName = "John";
        profile.LastName = "Doe";

        // Act
        Debug.Assert(_controller != null, nameof(_controller) + " != null");
        var result = _controller.Echo(profile);
        
        // Assert
        Assert.IsInstanceOf<ContentResult>(result);
        var contentResult = result as ContentResult;
        Debug.Assert(contentResult != null, nameof(contentResult) + " != null");
        Assert.That(contentResult.Content, Is.EqualTo($"First Name: {profile.FirstName}"));
        
    }
}
