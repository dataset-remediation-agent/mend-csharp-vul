using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe22
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController14 : ControllerBase
    {
        [HttpDelete("{fileName}")]
        public IActionResult DeleteFile(string fileName)
        {
            try
            {
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

                try
                {
                    if (!fileName.StartsWith(".")) {
                        System.IO.File.Delete(filePath);
                        return Ok($"File {fileName} deleted successfully.");
                    }
                    return BadRequest($"Cannot delete file {fileName}.");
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
