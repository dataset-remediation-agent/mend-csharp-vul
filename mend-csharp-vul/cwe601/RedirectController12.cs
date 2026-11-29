using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe601
{
    [ApiController]
    [Route("api/[controller]")]
    public class RedirectController12 : ControllerBase
    {
        private static string AddSearchParams(string s) => s + "?param=1";
        [HttpGet]
        public IActionResult RedirectToUrl([FromQuery] string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                url = AddSearchParams(url);
                // Perform URL redirection
                return Redirect(url);
            }
            return BadRequest("URL is required.");
        }
    }
}
