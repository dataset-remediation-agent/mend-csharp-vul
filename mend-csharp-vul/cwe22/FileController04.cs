using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe22
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController04 : ControllerBase
    {
        [HttpDelete("{folderName}")]
        public IActionResult DeleteFiles(string folderName)
        {
            try
            {
                string[] files = Directory.GetFiles(Path.Combine(Directory.GetCurrentDirectory(), folderName));
                foreach (string file in files)
                {
                    try
                    {
                        System.IO.File.Delete(file);   
                    }
                    catch (Exception)
                    {
                        return NotFound($"File {file} in {folderName} not found.");
                    }
                }
                return Ok($"Files in {folderName} deleted successfully.");

            }
            catch (Exception)
            {
                // Log exception details here
                return StatusCode(500, "An error occurred while deleting the file.");
            }
        }
    }
}
