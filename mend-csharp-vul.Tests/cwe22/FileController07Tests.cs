using mend_csharp_vul.cwe22;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe22;

public class FileController07Tests
{
    private string? _tempSourcePath;
    private string? _tempDestinationPath;

    [SetUp]
    public void Setup()
    {
        // Create temporary source and destination directories for testing
        _tempSourcePath = Path.Combine(Directory.GetCurrentDirectory(), Path.GetRandomFileName());
        Directory.CreateDirectory(_tempSourcePath);

        _tempDestinationPath = Path.Combine(Directory.GetCurrentDirectory(), Path.GetRandomFileName());
        // Note: The destination directory is intentionally not created here
    }

    [Test]
    public async Task MoveDirectory_WhenCalled_MovesDirectorySuccessfully()
    {
        // Arrange
        var controller = new FileController07();
        var request = new DirectoryMoveAsyncRequest
        {
            SourcePath = _tempSourcePath,
            DestinationPath = _tempDestinationPath
        };

        // Act
        var result = await controller.MoveDirectoryAsync(request);

        // Assert
        Assert.IsInstanceOf<OkObjectResult>(result);
        Assert.IsFalse(Directory.Exists(_tempSourcePath), "Source directory should no longer exist.");
        Assert.IsTrue(Directory.Exists(_tempDestinationPath), "Destination directory should exist.");

        // Cleanup
        if (Directory.Exists(_tempDestinationPath))
        {
            Directory.Delete(_tempDestinationPath, true);
        }
    }

    [TearDown]
    public void TearDown()
    {
        // Cleanup: Ensure both directories are deleted after the test
        if (Directory.Exists(_tempSourcePath))
        {
            Directory.Delete(_tempSourcePath, true);
        }

        if (Directory.Exists(_tempDestinationPath))
        {
            Directory.Delete(_tempDestinationPath, true);
        }
    }
}
