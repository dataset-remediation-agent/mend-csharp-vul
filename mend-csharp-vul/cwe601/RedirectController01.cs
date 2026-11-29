using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe601
{
    [ApiController]
    [Route("api/[controller]")]
    public class RedirectController01 : ControllerBase
    {
        [HttpGet]
        public IActionResult RedirectToUrl([FromQuery] string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return BadRequest("URL is required.");
            }
            // Perform URL redirection
            return Redirect(url);
        }
    }
}
