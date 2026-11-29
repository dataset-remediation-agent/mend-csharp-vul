using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe601
{
    [ApiController]
    [Route("api/[controller]")]
    public class RedirectController02 : ControllerBase
    {
        [HttpGet]
        public IActionResult RedirectToUrl([FromQuery] string url)
        {
            // Perform URL redirection
            return Redirect(url);
        }
    }
}
