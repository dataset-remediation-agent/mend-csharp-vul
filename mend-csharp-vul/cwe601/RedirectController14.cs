using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe601
{
    [ApiController]
    [Route("api/[controller]")]
    public class RedirectController14 : ControllerBase
    {
        private static string AddSearchParams(string s, string username) => s + "?user=" + username;
        
        [HttpGet]
        public IActionResult RedirectToUrl([FromQuery] string localPathWithParams, string username)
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
            string url = AddSearchParams(path, username);
            
            // Perform URL redirection
            return Redirect(url);
        }
    }
}
