using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe22
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileController16 : ControllerBase
    {
        private readonly string _contentRoot = Directory.GetCurrentDirectory();
        
        [HttpDelete("{day}")]
        public bool DeleteFile(string day)
        {
            var fileName = Path.Combine(_contentRoot, $"{day}.settings.json");
            try
            {
                if (System.IO.File.Exists(fileName))
                    System.IO.File.Delete(fileName);
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
    }
}
