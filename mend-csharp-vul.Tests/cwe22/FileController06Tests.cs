using mend_csharp_vul.cwe22;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe22;

[TestFixture]
public class FileController06Tests
{
    private const string TestFileName = "testfile__1_0.txt";
    private string? _fileName;

    [SetUp]
    public void Setup()
    {
        _fileName = TestFileName.Replace("__", "-").Replace("_", ".");
        // Create a test file
        File.WriteAllText(_fileName, "Hello, world!");
    }

    [Test]
    public void DeleteFile_FileExists_ReturnsOkResult()
    {
        // Arrange
        var controller = new FileController06();

        // Act
        var result = controller.DeleteFile(TestFileName);

        // Assert
        Assert.IsInstanceOf<OkObjectResult>(result);
        Assert.IsFalse(File.Exists(_fileName)); // Ensure the file was deleted
    }

    [TearDown]
    public void TearDown()
    {
        // Cleanup - if the test fails and the file still exists, delete it
        if (File.Exists(_fileName))
        {
            File.Delete(_fileName);
        }
    }
}
