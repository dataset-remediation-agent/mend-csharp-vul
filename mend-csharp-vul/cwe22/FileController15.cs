using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe22
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController15 : ControllerBase
    {
        public delegate string CombinePathDelegate(string fileName); // Delegate definition

        // Nested class containing the CombinePath method
        private class PathCombiner
        {
            public static string CombinePath(string file)
            {
                return Path.Combine(Directory.GetCurrentDirectory(), file);
            }
        }
        
        [HttpDelete("{fileName}")]
        public IActionResult DeleteFile(string fileName)
        {
            CombinePathDelegate fullPath = PathCombiner.CombinePath; // Delegate instantiation pointing to the nested class method
            try
            {
                string filePath = fullPath(fileName); // Using the delegate to get the full path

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
