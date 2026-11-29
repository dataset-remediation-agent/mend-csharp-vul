using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe22
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController13 : ControllerBase
    {
        private delegate string CombinePathDelegate(string fileName); // Delegate definition

        // Method matching the delegate signature
        private string CombinePathMethod(string file)
        {
            return Path.Combine(Directory.GetCurrentDirectory(), file);
        }
        
        [HttpDelete("{fileName}")]
        public IActionResult DeleteFile(string fileName)
        {
            CombinePathDelegate fullPath = CombinePathMethod; // Delegate instantiation
            try
            {
                string filePath = fullPath(fileName); // Using the delegate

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
