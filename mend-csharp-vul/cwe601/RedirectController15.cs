using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe601
{
    [ApiController]
    [Route("api/[controller]")]
    public class RedirectController15 : ControllerBase
    {
        private static string AddSearchParams(string s) => s + "?param=1";
        private static Boolean IsIndexUrl(string s) => s.Equals("index.html");
        [HttpGet]
        public IActionResult RedirectToUrl([FromQuery] string url)
        {
            if (string.IsNullOrEmpty(url)) return BadRequest("URL is required.");
            if (!IsIndexUrl(url))
            {
                // Perform URL redirection
                return Redirect(AddSearchParams(url));             
            }
            return BadRequest("URL is invalid.");
        }
    }
}
