using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe601
{
    [ApiController]
    [Route("api/[controller]")]
    public class RedirectController06 : ControllerBase
    {
        [HttpGet]
        public IActionResult RedirectToUrl([FromQuery] string localPathWithParams)
        {
            if (string.IsNullOrEmpty(localPathWithParams))
            {
                return BadRequest("URL is required.");
            }
            
            // Extracting the path and query string using string operations
            var path = localPathWithParams;

            var questionMarkIndex = localPathWithParams.IndexOf('?');
            if (questionMarkIndex != -1)
            {
                path = localPathWithParams.Substring(0, questionMarkIndex);
            }
            
            // Perform URL redirection
            return Redirect(path);
        }
    }
}
