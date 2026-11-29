using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.IO.Abstractions; // NuGet Package: System.IO.Abstractions

namespace mend_csharp_vul.cwe22
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController12 : ControllerBase
    {
        private readonly IFileSystem? _fileSystem;

        public FileController12(IFileSystem? fileSystem)
        {
            _fileSystem = fileSystem;
        }

        [HttpDelete("{fileName}")]
        public IActionResult DeleteFile(string fileName)
        {
            Debug.Assert(_fileSystem != null, nameof(_fileSystem) + " != null");
            var filePath = _fileSystem.Path.Combine(_fileSystem.Directory.GetCurrentDirectory(), fileName);
            try
            {
                _fileSystem.File.Delete(filePath);
                return Ok($"File {fileName} deleted successfully.");
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while deleting the file.");
            }
        }
    }
}
