using System.Diagnostics;
using mend_csharp_vul.cwe79;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe79;

public class EchoController14Tests
{
    private EchoController14? _controller;

    [SetUp]
    public void Setup()
    {
        _controller = new EchoController14();
    }

    [Test]
    public void Echo_WithValidMessage_ReturnsContentResult()
    {
        // Arrange
        string validMessage = "filename.txt";

        // Act
        Debug.Assert(_controller != null, nameof(_controller) + " != null");
        var result = _controller.Echo(validMessage);

        // Assert
        Assert.IsInstanceOf<ContentResult>(result);
        var contentResult = result as ContentResult;
        
        Assert.True( contentResult != null && contentResult.Content.Contains("<h2>Please note that .min/.max is no longer supported</h2>") );
        Assert.True( contentResult != null && contentResult.Content.Contains("<h3>Current serving mode is default</h3>") );
        Assert.True( contentResult != null && contentResult.Content.Contains("<h3>Please go to <a href='/filename.html'>Unversioned Link</a> to view the page</h3>") );
        Assert.True( contentResult != null && contentResult.Content.Contains("<h3></h3>") );
        Assert.True( contentResult != null && contentResult.Content.Contains("<h3><a href='/serve_mode=default'>Change to DEFAULT mode (unminified JS)</a></h3>") );
        Assert.True( contentResult != null && contentResult.Content.Contains("<h3><a href='/serve_mode=minified'>Change to COMPILED mode (minified JS)</a></h3>") );
        Assert.True( contentResult != null && contentResult.Content.Contains("<h3><a href='/serve_mode=cdn'>Change to CDN mode (prod JS)</a></h3>") );
    }
}
