using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe79
{
    [ApiController]
    [Route("api/[controller]")]
    public class EchoController02 : ControllerBase
    {
        [HttpGet]
        public IActionResult Echo([FromQuery] string message)
        {
            string htmlContent = $"<html><body><h1>Message:</h1><p>{message}</p></body></html>";
            return Content(htmlContent, "text/html");
        }
    }
}
