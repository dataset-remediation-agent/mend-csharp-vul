using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe22
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController05 : ControllerBase
    {
        [HttpPost("move")]
        public IActionResult MoveDirectory([FromBody] DirectoryMoveRequest request)
        {
            var sourcePath = request.SourcePath;
            var destinationPath = request.DestinationPath;

            try
            {
                Debug.Assert(sourcePath != null, nameof(sourcePath) + " != null");
                Debug.Assert(destinationPath != null, nameof(destinationPath) + " != null");
                Directory.Move(sourcePath, destinationPath);
                return Ok($"Directory moved from {sourcePath} to {destinationPath}.");
            }
            catch (Exception)
            {
                return StatusCode(500, $"An error occurred while moving the directory");
            }
        }
    }

    public class DirectoryMoveRequest
    {
        public string? SourcePath { get; set; }
        public string? DestinationPath { get; set; }
    }
}
