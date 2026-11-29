using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe22
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController09 : ControllerBase
    {
        [HttpGet("{fileName}")]
        public IActionResult CountLines(string fileName)
        {
            try
            {
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);
                String[] lines = System.IO.File.ReadAllLines(filePath);
                return Ok($"File {fileName} has {lines.Length} lines.");
            }
            catch (Exception)
            {
                // Log exception details here
                return StatusCode(500, "An error occurred while deleting the file.");
            }
        }
    }
}
