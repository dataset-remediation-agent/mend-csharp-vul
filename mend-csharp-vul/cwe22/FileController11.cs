using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe22
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController11 : ControllerBase
    {
        private readonly Func<string, string> _fullPath = file => Path.Combine(Directory.GetCurrentDirectory(), file);
        
        [HttpDelete("{fileName}")]
        public IActionResult DeleteFile(string fileName)
        {
            try
            {
                string filePath = _fullPath(fileName);

                try
                {
                    System.IO.File.Delete(filePath);
                    return Ok($"File {fileName} deleted successfully.");
                }
                catch (Exception)
                {
                    return NotFound($"File {fileName} not found.");
                }
            }
            catch (Exception)
            {
                // Log exception details here
                return StatusCode(500, "An error occurred while deleting the file.");
            }
        }
    }
}
