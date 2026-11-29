using mend_csharp_vul.cwe22;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe22;

[TestFixture]
public class FileController02Tests
{
    private const string TestFileName = "testfile.txt";

    [SetUp]
    public void Setup()
    {
        if (!Directory.Exists("temp"))
        {
            Directory.CreateDirectory("temp");
        }

        // Create a test file
        File.WriteAllText(Path.Combine("temp", TestFileName), "Hello, world!");
    }

    [Test]
    public void DeleteFile_FileExists_ReturnsOkResult()
    {
        // Arrange
        var controller = new FileController02();

        // Act
        var result = controller.DeleteFile(TestFileName);

        // Assert
        Assert.IsInstanceOf<OkObjectResult>(result);
        Assert.IsFalse(File.Exists(TestFileName)); // Ensure the file was deleted
    }

    [TearDown]
    public void TearDown()
    {
        // Cleanup - if the test fails and the file still exists, delete it
        if (File.Exists(Path.Combine("temp", TestFileName)))
        {
            File.Delete(Path.Combine("temp", TestFileName));
        }
    }
}
