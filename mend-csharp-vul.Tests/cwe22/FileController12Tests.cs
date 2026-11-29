using System.Diagnostics;
using System.IO.Abstractions.TestingHelpers;
using mend_csharp_vul.cwe22;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.Tests.cwe22
{
    [TestFixture]
    public class FileController12Tests
    {
        private MockFileSystem? _mockFileSystem;
        private FileController12? _controller;

        [SetUp]
        public void SetUp()
        {
            // Setup the mock file system
            _mockFileSystem = new MockFileSystem(new Dictionary<string, MockFileData>
            {
                { @"C:\temp\testfile.txt", new MockFileData("Test content") }
            });

            // Create instance of the controller with the mocked file system
            _controller = new FileController12(_mockFileSystem);
        }

        [Test]
        public void DeleteFile_FileExists_ReturnsOkResult()
        {
            // Arrange
            string fileName = "testfile.txt";
            Debug.Assert(_mockFileSystem != null, nameof(_mockFileSystem) + " != null");
            string directory = _mockFileSystem.Directory.GetCurrentDirectory();
            string filePath = _mockFileSystem.Path.Combine(directory, fileName);

            // Act
            Debug.Assert(_controller != null, nameof(_controller) + " != null");
            var result = _controller.DeleteFile(fileName);

            // Assert
            Assert.IsInstanceOf<OkObjectResult>(result);
            Assert.IsFalse(_mockFileSystem.File.Exists(filePath), "The file should have been deleted.");
        }
    }
}
