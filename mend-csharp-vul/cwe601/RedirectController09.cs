using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe601
{
    [ApiController]
    [Route("api/[controller]")]
    public class RedirectController09 : ControllerBase
    {
        [HttpGet]
        public IActionResult RedirectToUrl([FromQuery] string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                url = url + "?param=1";
                // Perform URL redirection
                return Redirect(url);              
            }
            return BadRequest("URL is required.");
        }
    }
}
