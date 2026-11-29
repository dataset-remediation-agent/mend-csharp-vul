using mend_csharp_vul.cwe22;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe22;

[TestFixture]
public class FileController04Tests
{
    private const string TestFolderName = "temp";

    [SetUp]
    public void Setup()
    {
        // Create a test file
        File.WriteAllText(Path.Combine(TestFolderName, "testFile1.txt"), "Hello, world!");
        File.WriteAllText(Path.Combine(TestFolderName, "testFile2.txt"), "Hello, world!");
    }

    [Test]
    public void DeleteFile_FileExists_ReturnsOkResult()
    {
        // Arrange
        var controller = new FileController04();

        // Act
        var result = controller.DeleteFiles(TestFolderName);

        // Assert
        Assert.IsInstanceOf<OkObjectResult>(result);
        Assert.IsFalse(File.Exists(TestFolderName)); // Ensure the file was deleted
    }

    [TearDown]
    public void TearDown()
    {
        // Cleanup - if the test fails and the file still exists, delete it
        if (File.Exists(TestFolderName))
        {
            File.Delete(TestFolderName);
        }
    }
}
