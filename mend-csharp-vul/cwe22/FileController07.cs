using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe22
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController07 : ControllerBase
    {
        [HttpPost("moveAsync")]
        public async Task<IActionResult> MoveDirectoryAsync([FromBody] DirectoryMoveAsyncRequest request)
        {
            var sourcePath = request.SourcePath;
            var destinationPath = request.DestinationPath;

            try
            {
                await Task.Run(() =>
                {
                    Debug.Assert(sourcePath != null, nameof(sourcePath) + " != null");
                    Debug.Assert(destinationPath != null, nameof(destinationPath) + " != null");
                    Directory.Move(sourcePath, destinationPath);
                });
                return Ok($"Directory moved from {sourcePath} to {destinationPath}.");
            }
            catch (Exception)
            {
                return StatusCode(500, $"An error occurred while moving the directory");
            }
        }
    }

    public class DirectoryMoveAsyncRequest
    {
        public string? SourcePath { get; set; }
        public string? DestinationPath { get; set; }
    }
}
