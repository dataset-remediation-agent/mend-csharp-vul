using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe601
{
    [ApiController]
    [Route("api/[controller]")]
    public class RedirectController05 : ControllerBase
    {
        [HttpGet]
        public IActionResult RedirectToUrl([FromQuery] string localPath)
        {
            if (string.IsNullOrEmpty(localPath))
            {
                return BadRequest("URL is required.");
            }
            
            // Parsing the local path to separate the path and query string
            var uri = new Uri("http://dummyhost" + localPath, UriKind.RelativeOrAbsolute);
            var path = uri.LocalPath;
            // Perform URL redirection
            return Redirect(path);
        }
    }
}
