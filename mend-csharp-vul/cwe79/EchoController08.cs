using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe79
{
    [ApiController]
    [Route("api/[controller]")]
    public class EchoController08 : ControllerBase
    {
        [HttpGet]
        public IActionResult Echo([FromQuery] string user)
        {
            var usernameRegex = new Regex("^[A-Za-z][A-Za-z0-9_]{2,19}$");

            if (usernameRegex.IsMatch(user))
            {
                string htmlContent = $"<html><body><h1>Message:</h1><p>{user}</p></body></html>";
                return Content(htmlContent, "text/html");   
            }
            return BadRequest("Invalid username format.");
        }
    }
}
